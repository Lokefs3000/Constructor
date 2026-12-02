using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Json;
using Primary.Assets;
using Primary.Assets.Types;
using Primary.Common;
using Primary.Serialization.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class ColorTypeConverter : TypeConverter<Color>
    {
        public override void Deserialize(ref Utf8JsonReader reader, out Color value)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                value = new Color(reader.GetSingle());
                return;
            }

            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException("Expected start array");

            Color v = default;
            for (int i = 0; i < 4; ++i)
            {
                reader.Read();

                if (reader.TokenType == JsonTokenType.EndArray)
                {
                    if (i == 1)
                    {
                        value = new Color(v.R, reader.GetSingle());
                        return;
                    }
                    else if (i == 2)
                    {
                        value = new Color(v.R, v.G, reader.GetSingle());
                        return;
                    }
                }

                v[i] = reader.GetSingle();
            }

            reader.Read();
            if (reader.TokenType != JsonTokenType.EndArray)
                throw new JsonException("Expected end array");

            value = v;
        }

        public override void Deserialize(JsonElement element, out Color value)
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                value = new Color(element.GetSingle());
                return;
            }

            if (element.ValueKind != JsonValueKind.Array)
                throw new JsonException("Expected start array");

            int length = element.GetArrayLength();
            if (length == 2)
            {
                value = new Color(element[0].GetSingle(), element[1].GetSingle());
                return;
            }
            else if (length == 3)
            {
                value = new Color(element[0].GetSingle(), element[1].GetSingle(), element[2].GetSingle());
                return;
            }

            Color v = default;
            for (int i = 0; i < 4; ++i)
            {
                v[i] = element[i].GetSingle();
            }

            value = v;
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in Color value)
        {
            bool rgbEqual = Vector3.All(value.AsVector3(), value.R);
            if (rgbEqual)
            {
                if (value.A >= 1.0f)
                {
                    writer.WriteNumberValue(value.R);
                }
                else
                {
                    writer.WriteStartArray();
                    writer.WriteNumberValue(value.R);
                    writer.WriteNumberValue(value.A);
                    writer.WriteEndArray();
                }
            }
            else
            {
                if (value.A >= 1.0f)
                {
                    writer.WriteStartArray();
                    writer.WriteNumberValue(value.R);
                    writer.WriteNumberValue(value.G);
                    writer.WriteNumberValue(value.B);
                    writer.WriteEndArray();
                }
                else
                {
                    writer.WriteStartArray();
                    writer.WriteNumberValue(value.R);
                    writer.WriteNumberValue(value.G);
                    writer.WriteNumberValue(value.B);
                    writer.WriteNumberValue(value.A);
                    writer.WriteEndArray();
                }
            }
        }
    }
}
