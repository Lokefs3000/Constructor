using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class SByteTypeConverter : TypeConverter<sbyte>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out sbyte value)
        {
            value = reader.GetSByte();
        }

        public override void Deserialize(JsonElement element, out sbyte value)
        {
            value = element.GetSByte();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in sbyte value)
        {
            writer.WriteNumberValue(value);
        }
    }
}
