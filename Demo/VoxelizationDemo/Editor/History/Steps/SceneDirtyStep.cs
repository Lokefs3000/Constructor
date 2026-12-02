using VoxelizationDemo.Editor.Tracking;

namespace VoxelizationDemo.Editor.History.Steps
{
    public sealed class SceneDirtyStep : IHistoryStep
    {
        private readonly Guid _sceneGuid;
        private readonly bool _wasDirtyAtStart;

        public SceneDirtyStep(SceneMetadata metadata)
        {
            _sceneGuid = metadata.Scene.Guid;
            _wasDirtyAtStart = metadata.IsDirty;
        }

        public void Undo()
        {
            if (EditorState.TryGetSceneData(_sceneGuid, out SceneMetadata? metadata))
                metadata.IsDirty = _wasDirtyAtStart;
        }

        public void Redo()
        {
            if (EditorState.TryGetSceneData(_sceneGuid, out SceneMetadata? metadata))
                metadata.IsDirty = !_wasDirtyAtStart;
        }
    }
}
