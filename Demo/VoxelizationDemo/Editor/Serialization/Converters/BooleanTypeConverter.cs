using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class BooleanTypeConverter : TypeConverter<bool>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out bool value)
        {
            value = reader.GetBoolean();
        }

        public override void Deserialize(JsonElement element, out bool value)
        {
            value = element.GetBoolean();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in bool value)
        {
            writer.WriteBooleanValue(value);
        }
    }
}
