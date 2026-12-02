using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using Primary.Mathematics;

namespace Primary.Physics
{
    public sealed class StaticRigidObjectGrid : IDisposable
    {
        private readonly Dictionary<Int3, StaticRigidObject> _grid;

        private bool _disposedValue;

        internal StaticRigidObjectGrid()
        {
            _grid = new Dictionary<Int3, StaticRigidObject>();
        }

        private void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    foreach (var (_, rigidObject) in _grid)
                    {
                        rigidObject.Dispose();
                    }

                    _grid.Clear();
                }

                _disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        internal StaticRigidObject GetRigidObject(Vector3 position)
        {
            Int3 point = (position / GridIntervalSize).AsInt3();

            ref StaticRigidObject? rigidObject = ref CollectionsMarshal.GetValueRefOrAddDefault(_grid, point, out bool exists);
            if (!exists || rigidObject == null)
            {
                rigidObject = new StaticRigidObject();
            }

            return rigidObject;
        }

        public const float GridIntervalSize = 64.0f;
    }
}
