using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class UInt32TypeConverter : TypeConverter<uint>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out uint value)
        {
            value = reader.GetUInt32();
        }

        public override void Deserialize(JsonElement element, out uint value)
        {
            value = element.GetUInt32();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in uint value)
        {
            writer.WriteNumberValue(value);
        }
    }
}
