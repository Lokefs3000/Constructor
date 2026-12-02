using System;
using System.Collections.Generic;
using System.Text;
using Arch.Core;
using CommunityToolkit.Diagnostics;
using Primary.Scenes;
using VoxelizationDemo.Editor.History.Steps;
using VoxelizationDemo.Editor.Tracking;

namespace VoxelizationDemo.Editor.History.Steps
{
    public sealed class CreateEntityStep : IHistoryStep
    {
        private readonly Guid _sceneUuid;
        private readonly Guid? _parentEntityUuid;

        private readonly Guid _entityUuid;

        public CreateEntityStep(Scene scene, SceneEntity parent, SceneEntity entity)
        {
            if (!parent.IsNull)
                Guard.IsReferenceEqualTo(scene, parent.Scene);

            _sceneUuid = scene.Guid;
            _parentEntityUuid = parent.IsNull ? null : EntityTracker.GetUuid(parent);

            _entityUuid = EntityTracker.GetUuid(entity);
        }

        public void Undo()
        {
            SceneEntity entity = EntityTracker.GetEntity(_entityUuid);
            if (!entity.IsNull)
            {
                entity.Destroy();
            }
        }

        public void Redo()
        {
            if (EditorState.TryGetSceneData(_sceneUuid, out SceneMetadata? metadata))
            {
                SceneEntity parent = _parentEntityUuid.HasValue ? EntityTracker.GetEntity(_parentEntityUuid.GetValueOrDefault()) : SceneEntity.Null;

                if (parent.IsNull == _parentEntityUuid.HasValue && parent.Scene == metadata)
                {
                    EntityTracker.SetNextEntityUuid(_entityUuid);
                    metadata.Scene.CreateEntity(parent);
                }
            }
        }
    }
}

namespace VoxelizationDemo.Editor
{
    public static partial class UndoHistory
    {
        public static SceneEntity RecordCreateEntity(Scene scene, SceneEntity parent)
        {
            SceneEntity entity = scene.CreateEntity(parent);
            Record(new CreateEntityStep(scene, scene.Root == parent ? SceneEntity.Null : parent, entity));

            return entity;
        }
    }
}
