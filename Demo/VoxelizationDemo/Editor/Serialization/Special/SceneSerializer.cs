using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Arch.Core;
using CommunityToolkit.Diagnostics;
using Primary.Collections;
using Primary.Components;
using Primary.Reflection;
using Primary.Scenes;
using Primary.Scenes.Json;
using VoxelizationDemo.Core;

namespace VoxelizationDemo.Editor.Serialization.Special
{
    internal static class SceneSerializer
    {
        public static void Serialize(Stream stream, Scene scene, JsonWriterOptions? writerOptions = null)
        {
            using Utf8JsonWriter writer = new Utf8JsonWriter(stream, writerOptions.GetValueOrDefault(new JsonWriterOptions
            {
                Indented = true,
                IndentSize = 4
            }));

            writer.WriteStartObject();
            Serialize(writer, scene);
            writer.WriteEndObject();
        }

        public static void Serialize(Utf8JsonWriter writer, Scene scene)
        {
            writer.WriteStartObject("hierchy");
            {
                EntitySerializer.Serialize(writer, scene.Root);
            }
            writer.WriteEndObject();
        }

        public static void Deserialize(ReadOnlySpan<byte> bytes, Scene scene, JsonReaderOptions? options = null)
        {
            JsonReaderOptions readerOptions = options ?? new JsonReaderOptions
            {
                CommentHandling = JsonCommentHandling.Skip
            };

            Utf8JsonReader reader = new Utf8JsonReader(bytes, readerOptions);
            using JsonDocument document = JsonDocument.ParseValue(ref reader);

            Deserialize(document.RootElement, scene);
        }

        public static void Deserialize(ref Utf8JsonReader reader, Scene scene)
        {
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            Deserialize(document.RootElement, scene);
        }

        public static void Deserialize(JsonElement rootElement, Scene scene)
        {
            if (rootElement.TryGetProperty("hierchy", out JsonElement hierchyElem))
            {
                EntitySerializer.Deserialize(hierchyElem, scene, SceneEntity.Null);
            }
        }

        private readonly record struct ComponentToSerialize(SceneEntity Entity, Type ComponentType);
    }
}
