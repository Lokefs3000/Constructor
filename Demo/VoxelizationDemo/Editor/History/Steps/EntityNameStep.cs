using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using CommunityToolkit.HighPerformance.Buffers;
using Primary.Scenes;
using VoxelizationDemo.Editor.History.Steps;
using VoxelizationDemo.Editor.Tracking;

namespace VoxelizationDemo.Editor.History.Steps
{
    public sealed class EntityNameStep : IHistoryStep
    {
        private readonly Guid _entityUuid;
        private readonly StringPool _stringPool;

        private readonly string _oldName;
        private readonly string _newName;

        public EntityNameStep(SceneEntity entity, string newName)
        {
            _entityUuid = EntityTracker.GetUuid(entity);
            _stringPool = StringPool.Shared;

            _oldName = _stringPool.GetOrAdd(entity.Name);
            _newName = newName;
        }

        public void Undo()
        {
            SceneEntity entity = EntityTracker.GetEntity(_entityUuid);
            if (!entity.IsNull)
            {
                entity.Name = _oldName;
            }
        }

        public void Redo()
        {
            SceneEntity entity = EntityTracker.GetEntity(_entityUuid);
            if (!entity.IsNull)
            {
                entity.Name = _newName;
            }
        }
    }
}

namespace VoxelizationDemo.Editor
{
    public static partial class UndoHistory
    {
        public static void RecordEntityName(SceneEntity entity, string newName)
        {
            if (entity.Name != newName)
            {
                Record(new EntityNameStep(entity, newName));
            }
        }
    }
}
