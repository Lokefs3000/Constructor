using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class Int32TypeConverter : TypeConverter<int>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out int value)
        {
            value = reader.GetInt32();
        }

        public override void Deserialize(JsonElement element, out int value)
        {
            value = element.GetInt32();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in int value)
        {
            writer.WriteNumberValue(value);
        }
    }
}
