using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Primary.Scenes;
using VoxelizationDemo.Core;
using VoxelizationDemo.Editor.History.Steps;
using VoxelizationDemo.Editor.Tracking;

namespace VoxelizationDemo.Editor
{
    internal sealed class EditorState
    {
        private readonly Dictionary<Scene, SceneMetadata> _sceneData;

        private SceneMetadata? _primaryScene;

        internal EditorState()
        {
            _sceneData = new Dictionary<Scene, SceneMetadata>();

            _primaryScene = null;

            SceneManager sceneManager = VoxelRuntime.Instance.SceneManager;

            sceneManager.SceneLoaded += (scene) =>
            {
                SceneMetadata metadata = new SceneMetadata(scene, null);
                _sceneData.Add(scene, metadata);

                _primaryScene = metadata;
            };

            sceneManager.SceneUnloaded += (scene) =>
            {
                _sceneData.Remove(scene);

                if (_primaryScene?.Scene == scene)
                {
                    Scene? newScene = VoxelRuntime.Instance.SceneManager.Scenes.LastOrDefault();
                    if (newScene != null)
                        _primaryScene = _sceneData[newScene];
                }
            };
        }

        public SceneMetadata? PrimaryScene { get => _primaryScene; set => _primaryScene = value; }

        public static bool TryGetSceneSourcePath(Scene scene, [NotNullWhen(true)] out string? sourcePath)
        {
            sourcePath = null;

            EditorState @this = EditorManager.Instance.EditorState;
            if (@this._sceneData.TryGetValue(scene, out SceneMetadata? metadata))
            {
                sourcePath = metadata.SourcePath;
            }

            return sourcePath != null;
        }

        public static void SetSceneSourcePath(Scene scene, string? sourcePath)
        {
            EditorState @this = EditorManager.Instance.EditorState;
            if (@this._sceneData.TryGetValue(scene, out SceneMetadata? metadata))
            {
                metadata.SourcePath = sourcePath;
            }
        }

        public static void MakeSceneDirty(Scene scene)
        {
            EditorState @this = EditorManager.Instance.EditorState;
            if (@this._sceneData.TryGetValue(scene, out SceneMetadata? metadata) && !metadata.IsDirty)
            {
                metadata.IsDirty = true;
                UndoHistory.Record(new SceneDirtyStep(metadata));
            }
        }

        public static void ClearSceneDirty(Scene scene)
        {
            EditorState @this = EditorManager.Instance.EditorState;
            if (@this._sceneData.TryGetValue(scene, out SceneMetadata? metadata) && metadata.IsDirty)
            {
                metadata.IsDirty = false;
                UndoHistory.Record(new SceneDirtyStep(metadata));
            }
        }

        public static bool TryGetSceneData(Guid sceneGuid, [NotNullWhen(true)] out SceneMetadata? metadata)
        {
            EditorState @this = EditorManager.Instance.EditorState;
            foreach (Scene scene in VoxelRuntime.Instance.SceneManager.Scenes)
            {
                if (scene.Guid == sceneGuid)
                {
                    return @this._sceneData.TryGetValue(scene, out metadata);
                }
            }

            metadata = null;
            return false;
        }

        public static bool TryGetSceneData(Scene scene, [NotNullWhen(true)] out SceneMetadata? metadata) => EditorManager.Instance.EditorState._sceneData.TryGetValue(scene, out metadata);
    }
}
