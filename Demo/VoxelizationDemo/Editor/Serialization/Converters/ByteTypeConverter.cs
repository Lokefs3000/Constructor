using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class ByteTypeConverter : TypeConverter<byte>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out byte value)
        {
            value = reader.GetByte();
        }

        public override void Deserialize(JsonElement element, out byte value)
        {
            value = element.GetByte();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in byte value)
        {
            writer.WriteNumberValue(value);
        }
    }
}
