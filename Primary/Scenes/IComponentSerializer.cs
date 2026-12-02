using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Primary.Scenes
{
    public interface IComponentSerializer<T> : IComponentSerializer
    {
        public void TryDeserialize(ISceneSerializer serializer, int djb2, JsonElement propertyValue, SceneEntity entity, ref T rawData);
        public void TrySerialize(ISceneSerializer serializer, Utf8JsonWriter writer, ref T rawData);
    }

    public interface IComponentSerializer
    {
        public void TryDeserialize(ISceneSerializer serializer, JsonElement element, SceneEntity entity);
        public void TrySerialize(ISceneSerializer serializer, Utf8JsonWriter writer, object obj);
    }
}
