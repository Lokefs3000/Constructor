using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Primary.Assets;
using Primary.Assets.Types;
using Primary.Serialization.Json;

namespace VoxelizationDemo.Editor.Serialization.Converters
{
    internal sealed class AssetDefinitionTypeConverter<T> : TypeConverter<T> where T : class, IAssetDefinition
    {
        public override void Deserialize(ref Utf8JsonReader reader, out T? value)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                value = null;
            }
            else
            {
                AssetId id = s_assetIdJsonConverter.Read(ref reader, typeof(T), JsonSerializerOptions.Default);
                if (!id.IsInvalid)
                {
                    value = AssetManager.LoadAsset<T>(id);
                }
                else
                {
                    value = null;
                }
            }
        }

        public override void Deserialize(JsonElement element, out T? value)
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                value = null;
            }
            else
            {
                AssetId id = s_assetIdJsonConverter.Read(element, typeof(T));
                if (!id.IsInvalid)
                {
                    value = AssetManager.LoadAsset<T>(id);
                }
                else
                {
                    value = null;
                }
            }
        }

        public override void SerializeToWriter(Utf8JsonWriter writer, in T? value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                s_assetIdJsonConverter.Write(writer, value.Id, JsonSerializerOptions.Default);
            }
        }

        private static readonly AssetIdJsonConverter s_assetIdJsonConverter = new AssetIdJsonConverter();
    }
}
