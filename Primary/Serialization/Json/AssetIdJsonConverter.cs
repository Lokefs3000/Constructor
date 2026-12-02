using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Primary.Assets;
using Primary.Assets.Types;

namespace Primary.Serialization.Json
{
    public sealed class AssetIdJsonConverter : JsonConverter<AssetId>
    {
        public AssetIdJsonConverter()
        {
        }

        public override AssetId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                reader.Read();

                if (reader.TokenType != JsonTokenType.String)
                    throw new JsonException("Expected GUID for asset id");
                if (!reader.TryGetGuid(out Guid guid))
                {
                    if (Engine.GlobalSingleton.AssetManager.IdProvider?.TryLookupIdForPath(reader.GetString()!, out FileId fileId) ?? false)
                    {
                        guid = fileId.Guid;
                    }
                    else
                    {
                        throw new JsonException("Failed to parse GUID");
                    }
                }

                reader.Read();

                if (reader.TokenType != JsonTokenType.Number)
                    throw new JsonException("Expected number id for local id");
                if (!reader.TryGetInt32(out int localId))
                    throw new JsonException("Failed to parse local id");

                reader.Read();

                if (reader.TokenType != JsonTokenType.EndArray)
                    throw new JsonException("Expected end of array for asset id");

                return new AssetId((FileId)guid, localId);
            }
            else if (reader.TokenType == JsonTokenType.String)
            {
                if (reader.TokenType != JsonTokenType.String)
                    throw new JsonException("Expected GUID for asset id");
                if (!reader.TryGetGuid(out Guid guid))
                {
                    if (Engine.GlobalSingleton.AssetManager.IdProvider?.TryLookupIdForPath(reader.GetString()!, out FileId fileId) ?? false)
                    {
                        guid = fileId.Guid;
                    }
                    else
                    {
                        throw new JsonException("Failed to parse GUID");
                    }
                }

                return new AssetId((FileId)guid);
            }
            else
            {
                throw new JsonException("Expected either array or GUID for asset id");
            }
        }

        public AssetId Read(JsonElement element, Type typeToConvert)
        {
            if (element.ValueKind == JsonValueKind.Array)
            {
                JsonElement e0 = element[0];
                if (e0.ValueKind != JsonValueKind.String)
                    throw new JsonException("Expected GUID for asset id");
                if (!e0.TryGetGuid(out Guid guid))
                {
                    if (Engine.GlobalSingleton.AssetManager.IdProvider?.TryLookupIdForPath(e0.GetString()!, out FileId fileId) ?? false)
                    {
                        guid = fileId.Guid;
                    }
                    else
                    {
                        throw new JsonException("Failed to parse GUID");
                    }
                }

                JsonElement e1 = element[1];
                if (e1.ValueKind != JsonValueKind.Number)
                    throw new JsonException("Expected number id for local id");
                if (!e1.TryGetInt32(out int localId))
                    throw new JsonException("Failed to parse local id");

                if (element.GetArrayLength() != 2)
                    throw new JsonException("Expected end of array for asset id");

                return new AssetId((FileId)guid, localId);
            }
            else if (element.ValueKind == JsonValueKind.String)
            {
                if (!element.TryGetGuid(out Guid guid))
                {
                    if (Engine.GlobalSingleton.AssetManager.IdProvider?.TryLookupIdForPath(element.GetString()!, out FileId fileId) ?? false)
                    {
                        guid = fileId.Guid;
                    }
                    else
                    {
                        throw new JsonException("Failed to parse GUID");
                    }
                }

                return new AssetId((FileId)guid);
            }
            else
            {
                throw new JsonException("Expected either array or GUID for asset id");
            }
        }

        public override void Write(Utf8JsonWriter writer, AssetId value, JsonSerializerOptions options)
        {
            if (value.IsInvalid)
            {
                writer.WriteNullValue();
            }
            else if (value.LocalId != AssetId.NoLocalId)
            {
                writer.WriteStartArray();
                writer.WriteStringValue(value.FileId.Guid);
                writer.WriteNumberValue(value.LocalId);
                writer.WriteEndArray();
            }
            else
            {
                writer.WriteStringValue(value.FileId.Guid);
            }
        }
    }
}
