using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class Vector2TypeConverter : TypeConverter<Vector2>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out Vector2 value)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                value = new Vector2(reader.GetSingle());
                return;
            }

            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException("Expected start array");

            Vector2 v = default;
            for (int i = 0; i < 2; ++i)
            {
                reader.Read();
                v[i] = reader.GetSingle();
            }

            reader.Read();
            if (reader.TokenType != JsonTokenType.EndArray)
                throw new JsonException("Expected end array");

            value = v;
        }

        public override void Deserialize(JsonElement element, out Vector2 value)
        {
            if (element.ValueKind == JsonValueKind.Number)
            {
                value = new Vector2(element.GetSingle());
                return;
            }

            if (element.ValueKind != JsonValueKind.Array)
                throw new JsonException("Expected start array");

            Vector2 v = default;
            for (int i = 0; i < 2; ++i)
            {
                v[i] = element[i].GetSingle();
            }

            value = v;
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in Vector2 value)
        {
            if (Vector2.All(value, value.X))
            {
                writer.WriteNumberValue(value.X);
            }
            else
            {
                writer.WriteStartArray();
                writer.WriteNumberValue(value.X);
                writer.WriteNumberValue(value.Y);
                writer.WriteEndArray();
            }
        }
    }
}
