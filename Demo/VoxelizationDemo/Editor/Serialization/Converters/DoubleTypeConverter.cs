using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class DoubleTypeConverter : TypeConverter<double>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out double value)
        {
            value = reader.GetDouble();
        }

        public override void Deserialize(JsonElement element, out double value)
        {
            value = element.GetDouble();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in double value)
        {
            writer.WriteNumberValue(value);
        }
    }
}
