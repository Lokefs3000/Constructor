using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class SingleTypeConverter : TypeConverter<float>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out float value)
        {
            value = reader.GetSingle();
        }

        public override void Deserialize(JsonElement element, out float value)
        {
            value = element.GetSingle();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in float value)
        {
            writer.WriteNumberValue(value);
        }
    }
}
