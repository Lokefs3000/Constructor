using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Primary.Scenes
{
    public interface IComponentFactory<T> : IComponentFactory
    {
        public ref T TryCreate(ISceneSerializer serializer, SceneEntity entity);
    }

    public interface IComponentFactory
    {
        public object TryCreateBoxed(ISceneSerializer serializer, SceneEntity entity);
        public void TryInitialize(ISceneSerializer serializer, SceneEntity entity);
    }
}
