using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class UInt16TypeConverter : TypeConverter<ushort>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out ushort value)
        {
            value = reader.GetUInt16();
        }

        public override void Deserialize(JsonElement element, out ushort value)
        {
            value = element.GetUInt16();
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in ushort value)
        {
            writer.WriteNumberValue(value);
        }
    }
}
