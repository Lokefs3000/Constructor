using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class QuaternionTypeConverter : TypeConverter<Quaternion>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out Quaternion value)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                value = new Vector4(reader.GetSingle()).AsQuaternion();
                return;
            }

            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException("Expected start array");

            Quaternion v = default;
            for (int i = 0; i < 4; ++i)
            {
                reader.Read();

                if (reader.TokenType == JsonTokenType.EndArray && i == 1)
                {
                    value = new Quaternion(new Vector3(v.X), reader.GetSingle());
                }

                v[i] = reader.GetSingle();
            }

            reader.Read();
            if (reader.TokenType != JsonTokenType.EndArray)
                throw new JsonException("Expected end array");

            value = v;
        }

        public override void Deserialize(JsonElement element, out Quaternion value)
        {
            if (element.ValueKind == JsonValueKind.Number)
            {
                value = new Vector4(element.GetSingle()).AsQuaternion();
                return;
            }

            if (element.ValueKind != JsonValueKind.Array)
                throw new JsonException("Expected start array");

            if (element.GetArrayLength() == 2)
            {
                value = new Quaternion(new Vector3(element[0].GetSingle()), element[1].GetSingle());
                return;
            }

            Quaternion v = default;
            for (int i = 0; i < 4; ++i)
            {
                v[i] = element[i].GetSingle();
            }

            value = v;
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in Quaternion value)
        {
            if (Vector3.All(value.AsVector4().AsVector3(), value.X))
            {
                writer.WriteStartArray();
                writer.WriteNumberValue(value.X);
                writer.WriteNumberValue(value.W);
                writer.WriteEndArray();
            }
            else
            {
                writer.WriteStartArray();
                writer.WriteNumberValue(value.X);
                writer.WriteNumberValue(value.Y);
                writer.WriteNumberValue(value.Z);
                writer.WriteNumberValue(value.W);
                writer.WriteEndArray();
            }
        }
    }
}
