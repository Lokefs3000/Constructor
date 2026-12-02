using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Primary.Components;

namespace Primary.Scenes
{
    public interface ISceneSerializer
    {
        public bool TryDeserializeValue<T>(JsonElement element, bool canBeNull, out T? value);
        public void SerializeValue<T>(Utf8JsonWriter writer, T? value);

        public void DeserializeBaseType<T>(JsonElement element, int djb2, T rawData) where T : class, IComponent;
    }
}
