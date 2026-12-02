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
    public sealed class EntityEnabledStep : IHistoryStep
    {
        private readonly Guid _entityUuid;

        private readonly bool _wasEnabled;
        private readonly bool _isEnabled;

        public EntityEnabledStep(SceneEntity entity, bool isEnabled)
        {
            _entityUuid = EntityTracker.GetUuid(entity);

            _wasEnabled = entity.Enabled;
            _isEnabled = isEnabled;
        }

        public void Undo()
        {
            SceneEntity entity = EntityTracker.GetEntity(_entityUuid);
            if (!entity.IsNull)
            {
                entity.Enabled = _wasEnabled;
            }
        }

        public void Redo()
        {
            SceneEntity entity = EntityTracker.GetEntity(_entityUuid);
            if (!entity.IsNull)
            {
                entity.Enabled = _isEnabled;
            }
        }
    }
}

namespace VoxelizationDemo.Editor
{
    public static partial class UndoHistory
    {
        public static void RecordEntityEnabled(SceneEntity entity, bool isEnabled)
        {
            if (entity.Enabled != isEnabled)
            {
                Record(new EntityEnabledStep(entity, isEnabled));
            }
        }
    }
}
