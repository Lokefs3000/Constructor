using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class Vector3TypeConverter : TypeConverter<Vector3>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out Vector3 value)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                value = new Vector3(reader.GetSingle());
                return;
            }

            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException("Expected start array");

            Vector3 v = default;
            for (int i = 0; i < 3; ++i)
            {
                reader.Read();
                v[i] = reader.GetSingle();
            }

            reader.Read();
            if (reader.TokenType != JsonTokenType.EndArray)
                throw new JsonException("Expected end array");

            value = v;
        }

        public override void Deserialize(JsonElement element, out Vector3 value)
        {
            if (element.ValueKind == JsonValueKind.Number)
            {
                value = new Vector3(element.GetSingle());
                return;
            }

            if (element.ValueKind != JsonValueKind.Array)
                throw new JsonException("Expected start array");

            Vector3 v = default;
            for (int i = 0; i < 3; ++i)
            {
                v[i] = element[i].GetSingle();
            }

            value = v;
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in Vector3 value)
        {
            if (Vector3.All(value, value.X))
            {
                writer.WriteNumberValue(value.X);
            }
            else
            {
                writer.WriteStartArray();
                writer.WriteNumberValue(value.X);
                writer.WriteNumberValue(value.Y);
                writer.WriteNumberValue(value.Z);
                writer.WriteEndArray();
            }
        }
    }
}
