using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class UInt64TypeConverter : TypeConverter<ulong>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out ulong value)
        {
            value = reader.GetUInt64();
        }

        public override void Deserialize(JsonElement element, out ulong value)
        {
            value = element.GetUInt64();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in ulong value)
        {
            writer.WriteNumberValue(value);
        }
    }
}
