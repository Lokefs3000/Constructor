using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class Int64TypeConverter : TypeConverter<long>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out long value)
        {
            value = reader.GetInt64();
        }

        public override void Deserialize(JsonElement element, out long value)
        {
            value = element.GetInt64();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in long value)
        {
            writer.WriteNumberValue(value);
        }
    }
}
