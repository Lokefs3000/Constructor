using System;
using System.Buffers;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Arch.Core;
using Arch.Core.Extensions;
using Collections.Pooled;
using CommunityToolkit.Diagnostics;
using Primary.Collections;
using Primary.Common;
using Primary.Components;
using Primary.Reflection;
using Primary.Scenes;
using Primary.Scenes.Components;
using VoxelizationDemo.Editor.Tracking;
using ComponentRegistry = Primary.Scenes.Components.ComponentRegistry;

namespace VoxelizationDemo.Editor.Serialization.Special
{
    internal static class EntitySerializer
    {
        public static void Serialize(Stream stream, SceneEntity targetEntity, JsonWriterOptions? writerOptions = null)
        {
            if (targetEntity.HasComponent<DontSerializeTag>())
            {
                return;
            }

            using Utf8JsonWriter writer = new Utf8JsonWriter(stream, writerOptions.GetValueOrDefault());

            writer.WriteStartObject();
            Serialize(writer, targetEntity);
            writer.WriteEndObject();
        }

        public static void Serialize(Utf8JsonWriter writer, SceneEntity targetEntity)
        {
            if (targetEntity.HasComponent<DontSerializeTag>())
            {
                return;
            }

            SerializationManager serialization = EditorManager.Instance.SerializationManager;

            int totalEntityCount = 0;

            Dictionary<Signature, List<SceneEntity>> signatures = new Dictionary<Signature, List<SceneEntity>>();
            Dictionary<SceneEntity, int> entityIndices = new Dictionary<SceneEntity, int>();

            List<(SceneEntity Entity, SceneEntity Parent)> relationships = new List<(SceneEntity Entity, SceneEntity Parent)>();

            ResolveAllDescending(targetEntity, SceneEntity.Null);

            using RentedArray<byte> formatBuffer = new RentedArray<byte>(256);

            writer.WriteNumber("totalCount", totalEntityCount);
            writer.WriteStartArray("signatures"u8);
            {
                foreach (var (signature, entitiesForSignature) in signatures)
                {
                    writer.WriteStartObject();
                    {
                        using RentedList<Type> types = new RentedList<Type>();

                        writer.WriteStartArray("types"u8);
                        {
                            foreach (ComponentType componentType in signature.Components)
                            {
                                Type type = componentType.Type;
                                if (!s_ignoredComponents.Contains(type) && serialization.IsSerializable(type))
                                {
                                    writer.WriteStringValueSegment(type.FullName, false);
                                    writer.WriteStringValueSegment(", ", false);
                                    writer.WriteStringValueSegment(type.Assembly.GetName().Name, true);

                                    types.Add(type);
                                }
                            }
                        }
                        writer.WriteEndArray();

                        writer.WriteNumber("count"u8, entitiesForSignature.Count);

                        writer.WriteStartArray("entities");
                        {
                            foreach (SceneEntity entity in entitiesForSignature)
                            {
                                writer.WriteStartObject();
                                {
                                    writer.WriteString("uuid", EntityTracker.GetUuid(entity));
                                    writer.WriteString("name", entity.Name);
                                    writer.WriteBoolean("enabled", entity.Enabled);

                                    writer.WriteStartArray("components");
                                    {
                                        foreach (Type type in types)
                                        {
                                            if (!serialization.ComponentSerializer.IsSerializable(type))
                                            {
                                                writer.WriteNullValue();
                                            }
                                            else
                                            {
                                                writer.WriteStartObject();
                                                serialization.ComponentSerializer.Serialize(type, writer, entity.GetComponent(type)!);
                                                writer.WriteEndObject();
                                            }
                                        }
                                    }
                                    writer.WriteEndArray();
                                }
                                writer.WriteEndObject();
                            }
                        }
                        writer.WriteEndArray();
                    }
                    writer.WriteEndObject();
                }
            }
            writer.WriteEndArray();

            writer.WriteStartObject("relationships");
            {
                foreach (var (entity, parent) in relationships)
                {
                    Guard.IsTrue(entityIndices[entity].TryFormat(formatBuffer.Span, out int bytesWritten));
                    writer.WriteNumber(formatBuffer.Span[..bytesWritten], entityIndices[parent]);
                }
            }
            writer.WriteEndObject();

            void ResolveAllDescending(SceneEntity entity, SceneEntity parent)
            {
                if (entity.HasComponent<DontSerializeTag>())
                    return;

                if (!entity.IsSceneRoot)
                {
                    World world = World.Worlds[entity.WrappedEntity.WorldId];
                    ref EntityData entityData = ref world.GetEntityData(entity.WrappedEntity);

                    ref List<SceneEntity>? entityList = ref CollectionsMarshal.GetValueRefOrAddDefault(signatures, entityData.Archetype.Signature, out bool exists);
                    if (!exists || entityList == null)
                    {
                        entityList = [entity];
                    }
                    else
                    {
                        entityList.Add(entity);
                    }

                    if (!parent.IsNull)
                    {
                        relationships.Add((entity, parent));
                    }

                    entityIndices.Add(entity, totalEntityCount++);

                    parent = entity;
                }
                else
                {
                    parent = SceneEntity.Null;
                }

                foreach (SceneEntity children in entity.Children)
                {
                    ResolveAllDescending(children, parent);
                }
            }
        }

        public static void Deserialize(ReadOnlySpan<byte> bytes, Scene scene, SceneEntity parentEntity, JsonReaderOptions? options = null)
        {
            JsonReaderOptions readerOptions = options ?? new JsonReaderOptions
            {
                CommentHandling = JsonCommentHandling.Skip
            };

            Utf8JsonReader reader = new Utf8JsonReader(bytes, readerOptions);
            using JsonDocument document = JsonDocument.ParseValue(ref reader);

            Deserialize(document.RootElement, scene, parentEntity);
        }

        public static void Deserialize(Stream stream, Scene scene, SceneEntity parentEntity, JsonDocumentOptions? options = null)
        {
            JsonDocumentOptions documentOptions = options ?? new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip
            };

            using JsonDocument document = JsonDocument.Parse(stream, documentOptions);
            Deserialize(document.RootElement, scene, parentEntity);
        }

        public static void Deserialize(ref Utf8JsonReader reader, Scene scene, SceneEntity parentEntity)
        {
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            Deserialize(document.RootElement, scene, parentEntity);
        }

        public static void Deserialize(JsonElement rootElement, Scene scene, SceneEntity parentEntity)
        {
            World world = scene.World;
            SerializationManager serializer = EditorManager.Instance.SerializationManager;
            SceneEntityManager entityManager = SceneEntityManager.Instance;

            int totalEntityCount = rootElement.GetProperty("totalCount").GetInt32();
            int currentEntityOffset = 0;

            using RentedArray<SceneEntity> entities = new RentedArray<SceneEntity>(totalEntityCount);

            JsonElement signaturesElem = rootElement.GetProperty("signatures");
            foreach (JsonElement signatureElem in signaturesElem.EnumerateArray())
            {
                using RentedList<ComponentType> signatureTypes = new RentedList<ComponentType>();
                using RentedList<Type> rawTypes = new RentedList<Type>();
                foreach (JsonElement signatureTypeElem in signatureElem.GetProperty("types").EnumerateArray())
                {
                    Type? type = SceneEntityManager.Instance.FindComponentFromFullName(signatureTypeElem.GetString() ?? string.Empty);
                    Guard.IsNotNull(type);

                    signatureTypes.Add(type);
                    rawTypes.Add(type);
                }

                int count = signatureElem.GetProperty("count").GetInt32();
                scene.CreateEntities(SceneEntity.Null, signatureTypes.AsSpan(), entities.Span.Slice(currentEntityOffset, count));

                foreach (JsonElement entityElem in signatureElem.GetProperty("entities").EnumerateArray())
                {
                    SceneEntity entity = entities[currentEntityOffset++];

                    EntityTracker.SetUuid(entity, entityElem.GetProperty("uuid").GetGuid());
                    entity.Name = entityElem.GetProperty("name").GetString() ?? string.Empty;
                    entity.Enabled = entityElem.GetProperty("enabled").GetBoolean();

                    JsonElement componentsArrayElem = entityElem.GetProperty("components");
                    for (int i = 0; i < rawTypes.Count; ++i)
                    {
                        JsonElement componentDataElem = componentsArrayElem[i];
                        if (componentDataElem.ValueKind == JsonValueKind.Null)
                        {
                            serializer.ComponentSerializer.Initialize(rawTypes[i], entity);
                        }
                        else
                        {
                            serializer.ComponentSerializer.Initialize(rawTypes[i], entity);
                            serializer.ComponentSerializer.Deserialize(rawTypes[i], componentDataElem, entity);
                        }

                        if (entityManager.DependencyGraph.Dependencies.TryGetValue(rawTypes[i], out ComponentDependency dependency))
                        {
                            foreach (ComponentConnection connection in dependency.Connections)
                            {
                                if ((connection.Type == ConnectionType.Connected || connection.Type == ConnectionType.DependsOn) && !rawTypes.Contains(connection.Component))
                                {
                                    serializer.ComponentSerializer.Initialize(connection.Component, entity);
                                }
                            }
                        }
                    }
                }
            }

            JsonElement relationshipsElem = rootElement.GetProperty("relationships");
            foreach (JsonProperty relationshipProperty in relationshipsElem.EnumerateObject())
            {
                SceneEntity entity = entities[int.Parse(relationshipProperty.Name)];
                SceneEntity parent = entities[relationshipProperty.Value.GetInt32()];

                entity.Parent = parent;
            }
        }

        private static readonly FrozenSet<Type> s_ignoredComponents = [
            typeof(EntityScene),
            typeof(EntityEnabled),
            typeof(EntityName),
            typeof(EntityRelationship),
            typeof(EntityRelationships)
            ];
    }
}
