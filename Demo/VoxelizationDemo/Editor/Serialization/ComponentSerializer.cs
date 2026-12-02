using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Arch.Core;
using CommunityToolkit.HighPerformance;
using Primary.Collections;
using Primary.Components;
using Primary.Scenes;

namespace VoxelizationDemo.Editor.Serialization
{
    internal sealed class ComponentSerializer
    {
        private readonly SerializationManager _manager;

        private readonly Dictionary<Type, (IComponentSerializer Serializer, IComponentFactory? Factory)> _components;

        internal ComponentSerializer(SerializationManager manager)
        {
            _manager = manager;

            _components = new Dictionary<Type, (IComponentSerializer Serializer, IComponentFactory? Factory)>();
        }

        internal void RemoveEntriesFromAssembly(Assembly assembly)
        {
            using RentedList<Type> keysToRemove = new RentedList<Type>();
            foreach (var (type, data) in _components)
            {
                if (type.Assembly == assembly ||
                    data.Serializer.GetType().Assembly == assembly)
                {
                    keysToRemove.Add(type);
                }
            }

            if (!keysToRemove.IsEmpty)
            {
                foreach (Type key in keysToRemove)
                {
                    _components.Remove(key);
                }
            }
        }

        internal void RegisterSerializer(Type type, ComponentSerializerAttribute? attribute)
        {
            attribute ??= type.GetCustomAttribute<ComponentSerializerAttribute>();
            if (attribute == null)
            {
                AppLog.Editor.Warning("Failed to get serializer attribute on potential component serializer '{type}'", type);
                return;
            }

            if (_components.ContainsKey(attribute.Type))
            {
                AppLog.Editor.Warning("Potential component serializer '{type}' could not be added because the target component already has a serializer '{comp}'", type, attribute.Type);
                return;
            }

            object? serializer = type.GetField("Instance", BindingFlags.Static | BindingFlags.Public)?.GetValue(null);
            if (serializer == null)
            {
                AppLog.Editor.Warning("Failed to find public static instance on potential component serializer '{type}'", type);
                return;
            }

            IComponentSerializer? componentSerializer = serializer as IComponentSerializer;
            IComponentFactory? componentFactory = serializer as IComponentFactory;
            if (componentSerializer == null)
            {
                AppLog.Editor.Warning("Potential component serializer '{type}' could not be cast to a '{interface}'", type, typeof(IComponentSerializer));
                return;
            }

            _components.Add(attribute.Type, (componentSerializer, componentFactory));
        }

        public bool IsSerializable(Type type) => _components.ContainsKey(type);

        public bool Serialize(Type componentType, Utf8JsonWriter writer, IComponent component)
        {
            ref (IComponentSerializer Serializer, IComponentFactory? _) data = ref CollectionsMarshal.GetValueRefOrNullRef(_components, componentType);
            if (Unsafe.IsNullRef(in data))
            {
                return false;
            }

            data.Serializer.TrySerialize(_manager, writer, component);
            return true;
        }

        public bool Serialize<T>(Utf8JsonWriter writer, ref T component) where T : IComponent
        {
            ref (IComponentSerializer Serializer, IComponentFactory? _) data = ref CollectionsMarshal.GetValueRefOrNullRef(_components, typeof(T));
            if (Unsafe.IsNullRef(in data))
            {
                return false;
            }

            ((IComponentSerializer<T>)data.Serializer).TrySerialize(_manager, writer, ref component);
            return true;
        }

        public bool Deserialize(Type componentType, JsonElement element, SceneEntity entity)
        {
            ref (IComponentSerializer Serializer, IComponentFactory? _) data = ref CollectionsMarshal.GetValueRefOrNullRef(_components, componentType);
            if (Unsafe.IsNullRef(in data))
            {
                return false;
            }

            data.Serializer.TryDeserialize(_manager, element, entity);
            return true;
        }

        public bool Deserialize<T>(JsonElement element, SceneEntity entity) where T : IComponent
        {
            ref (IComponentSerializer Serializer, IComponentFactory? _) data = ref CollectionsMarshal.GetValueRefOrNullRef(_components, typeof(T));
            if (Unsafe.IsNullRef(in data))
            {
                return false;
            }

            ref T component = ref entity.AddComponent<T>();
            if (Unsafe.IsNullRef(in data))
            {
                return false;
            }

            IComponentSerializer<T> serializer = (IComponentSerializer<T>)data.Serializer;
            foreach (JsonProperty property in element.EnumerateObject())
            {
                serializer.TryDeserialize(_manager, property.Name.GetDjb2HashCode(), property.Value, entity, ref component);
            }

            return true;
        }

        public bool Deserialize<T>(JsonElement element, int djb2, ref T rawData) where T : IComponent
        {
            ref (IComponentSerializer Serializer, IComponentFactory? _) data = ref CollectionsMarshal.GetValueRefOrNullRef(_components, typeof(T));
            if (Unsafe.IsNullRef(in data))
            {
                return false;
            }

            ((IComponentSerializer<T>)data.Serializer).TryDeserialize(_manager, djb2, element, SceneEntity.Null, ref rawData);
            return true;
        }

        public bool Initialize(Type componentType, SceneEntity entity)
        {
            ref (IComponentSerializer _, IComponentFactory? Factory) data = ref CollectionsMarshal.GetValueRefOrNullRef(_components, componentType);
            if (Unsafe.IsNullRef(in data) || data.Factory == null)
            {
                return false;
            }

            data.Factory.TryInitialize(_manager, entity);
            return true;
        }

        public IComponent? Create(Type componentType, SceneEntity entity)
        {
            ref (IComponentSerializer _, IComponentFactory? Factory) data = ref CollectionsMarshal.GetValueRefOrNullRef(_components, componentType);
            if (Unsafe.IsNullRef(in data) || data.Factory == null)
            {
                return null;
            }

            return data.Factory.TryCreateBoxed(_manager, entity) as IComponent;
        }

        public ref T Create<T>(SceneEntity entity) where T : IComponent
        {
            ref (IComponentSerializer _, IComponentFactory? Factory) data = ref CollectionsMarshal.GetValueRefOrNullRef(_components, typeof(T));
            if (Unsafe.IsNullRef(in data) || data.Factory == null)
            {
                return ref Unsafe.NullRef<T>();
            }

            return ref ((IComponentFactory<T>)data.Factory).TryCreate(_manager, entity);
        }
    }
}
