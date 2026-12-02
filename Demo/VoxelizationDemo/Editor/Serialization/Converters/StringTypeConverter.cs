using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class StringTypeConverter : TypeConverter<string>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out string? value)
        {
            value = reader.GetString();
        }

        public override void Deserialize(JsonElement element, out string? value)
        {
            value = element.GetString();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in string? value)
        {
            writer.WriteStringValue(value);
        }
    }
}
