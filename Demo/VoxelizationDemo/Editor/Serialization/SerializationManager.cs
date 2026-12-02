using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Primary.Scenes;
using Primary.Scripting;
using Primary.Components;
using VoxelizationDemo.Core;
using VoxelizationDemo.Editor.Serialization.Converters;

namespace VoxelizationDemo.Editor.Serialization
{
    internal sealed class SerializationManager : ISceneSerializer
    {
        // Databases
        private readonly PropertyDatabase _propertyDatabase;
        private readonly ConverterDatabase _converterDatabase;

        // Serializers
        private readonly ObjectSerializer _objectSerializer;
        private readonly ComponentSerializer _componentSerializer;

        internal SerializationManager()
        {
            _propertyDatabase = new PropertyDatabase();
            _converterDatabase = new ConverterDatabase();

            _objectSerializer = new ObjectSerializer(this);
            _componentSerializer = new ComponentSerializer(this);

            ScriptingManager scripting = VoxelRuntime.Instance.ScriptingManager;
            scripting.AssemblyUnloading += OnAssemblyUnloading;
            scripting.TypeLoader.AddCallbackForTypeLoad<ComponentSerializerAttribute>(OnComponentSerializerTypeLoaded);
        }

        private void OnAssemblyUnloading(Assembly assembly)
        {
            _propertyDatabase.RemoveEntriesFromAssembly(assembly);
            _converterDatabase.RemoveEntriesFromAssembly(assembly);
            _componentSerializer.RemoveEntriesFromAssembly(assembly);
        }

        private void OnComponentSerializerTypeLoaded(Type type, Attribute targetAttribute, ReadOnlySpan<Attribute> allAttributes)
        {
            _componentSerializer.RegisterSerializer(type, targetAttribute as ComponentSerializerAttribute);
        }

        internal bool IsSerializable(Type type)
        {
            PropertyList propertyList = _propertyDatabase.QueryProperties(type);
            return propertyList.IsSerializable;
        }

        bool ISceneSerializer.TryDeserializeValue<T>(JsonElement element, bool canBeNull, out T? value) where T : default
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                if (canBeNull)
                {
                    value = default;
                    return true;
                }
                else
                {
                    value = default;
                    return false;
                }
            }

            if (_converterDatabase.TryGetConverter(out TypeConverter<T>? typeConverter))
            {
                try
                {
                    typeConverter.Deserialize(element, out value);
                    return true;
                }
                catch (Exception ex)
                {
                    AppLog.Editor.Warning(ex, "Failed to deserialize value '{value}'", element.ToString());
                }
            }

            AppLog.Editor.Warning("Failed to find type converter for value '{type}'", typeof(T));

            value = default;
            return false;
        }

        void ISceneSerializer.SerializeValue<T>(Utf8JsonWriter writer, T? value) where T : default
        {
            if (_converterDatabase.TryGetConverter(out TypeConverter<T>? typeConverter))
            {
                typeConverter.SerializeToWriter(writer, in value);
                return;
            }

            AppLog.Editor.Warning("Failed to find type converter for value '{type}'", typeof(T));
        }

        void ISceneSerializer.DeserializeBaseType<T>(JsonElement element, int djb2, T rawData)
        {
            _componentSerializer.Deserialize(element, djb2, ref rawData);
        }

        internal PropertyDatabase PropertyDatabase => _propertyDatabase;
        internal ConverterDatabase ConverterDatabase => _converterDatabase;

        internal ObjectSerializer ObjectSerializer => _objectSerializer;
        internal ComponentSerializer ComponentSerializer => _componentSerializer;
    }
}
