using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Primary.Assets.Types;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal interface ITypeConverter
    {
        public void SerializeToWriter(Utf8JsonWriter writer, ValueSource valueSource, object boxed);
        public void DeserializeToProperty(ref Utf8JsonReader reader, ValueSource valueSource, object boxed);
    }

    internal abstract class TypeConverter<T> : ITypeConverter
    {
        public abstract void SerializeToWriter(Utf8JsonWriter writer, in T? value);
        public abstract void Deserialize(ref Utf8JsonReader reader, out T? value);
        public abstract void Deserialize(JsonElement element, out T? value);

        public virtual void SerializeToWriter(Utf8JsonWriter writer, ValueSource valueSource, object boxed)
        {
            T? value = valueSource.Get<T>(boxed);
            SerializeToWriter(writer, in value);
        }

        public virtual void DeserializeToProperty(ref Utf8JsonReader reader, ValueSource valueSource, object boxed)
        {
            Deserialize(ref reader, out T? value);
            valueSource.Set(boxed, value);
        }
    }
}
