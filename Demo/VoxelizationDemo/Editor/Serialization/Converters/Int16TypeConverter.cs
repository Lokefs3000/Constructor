using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class Int16TypeConverter : TypeConverter<short>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out short value)
        {
            value = reader.GetInt16();
        }

        public override void Deserialize(JsonElement element, out short value)
        {
            value = element.GetInt16();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in short value)
        {
            writer.WriteNumberValue(value);
        }
    }
}
