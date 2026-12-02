using System;
using System.Collections.Generic;
using System.Text;
using Primary.Scenes;

namespace VoxelizationDemo.Editor.Tracking
{
    public sealed class SceneMetadata
    {
        private readonly Scene _scene;

        private string? _sourcePath;
        private bool _isDirty;

        internal SceneMetadata(Scene scene, string? sourcePath)
        {
            _scene = scene;

            _sourcePath = sourcePath;
            _isDirty = false;
        }

        public Scene Scene => _scene;

        public string? SourcePath { get => _sourcePath; set => _sourcePath = value; }
        public bool IsDirty { get => _isDirty; set => _isDirty = value; }

        public static bool operator ==(SceneMetadata? metadata, Scene? scene) => ReferenceEquals(metadata?._scene, scene);
        public static bool operator !=(SceneMetadata? metadata, Scene? scene) => !ReferenceEquals(metadata?._scene, scene);

        public static bool operator ==(Scene? scene, SceneMetadata? metadata) => ReferenceEquals(metadata?._scene, scene);
        public static bool operator !=(Scene? scene, SceneMetadata? metadata) => !ReferenceEquals(metadata?._scene, scene);
    }
}
