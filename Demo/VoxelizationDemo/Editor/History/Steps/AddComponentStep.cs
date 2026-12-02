using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using CommunityToolkit.HighPerformance.Buffers;
using Primary.Components;
using Primary.Scenes;
using VoxelizationDemo.Editor.History.Steps;
using VoxelizationDemo.Editor.Tracking;

namespace VoxelizationDemo.Editor.History.Steps
{
    public sealed class AddComponentStep : IHistoryStep
    {
        private readonly Guid _entityUuid;

        private readonly Type _componentType;

        public AddComponentStep(SceneEntity entity, Type componentType)
        {
            _entityUuid = EntityTracker.GetUuid(entity);

            _componentType = componentType;
            entity.AddComponent(componentType);
        }

        public void Undo()
        {
            SceneEntity entity = EntityTracker.GetEntity(_entityUuid);
            if (!entity.IsNull)
            {
                entity.RemoveComponent(_componentType);
            }
        }

        public void Redo()
        {
            SceneEntity entity = EntityTracker.GetEntity(_entityUuid);
            if (!entity.IsNull)
            {
                entity.AddComponent(_componentType);
            }
        }
    }
}

namespace VoxelizationDemo.Editor
{
    public static partial class UndoHistory
    {
        public static void RecordAddComponent(SceneEntity entity, Type componentType)
        {
            if (!entity.HasComponent(componentType))
            {
                Record(new AddComponentStep(entity, componentType));
            }
        }

        public static void RecordAddComponent<T>(SceneEntity entity) where T : IComponent
        {
            if (!entity.HasComponent<T>())
            {
                Record(new AddComponentStep(entity, typeof(T)));
            }
        }
    }
}
