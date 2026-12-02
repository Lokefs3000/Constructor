using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Interop.PhysX;
using Primary.Common;
using Primary.Components;
using Primary.Console;
using Primary.Scenes;

namespace Primary.Physics
{
    public unsafe sealed class PhysicsManager : IDisposable
    {
        private readonly PhysicsConfig _config;

        private readonly PhysXManager _physXManager;
        private readonly PhysicsTree _physicsTree;
        private readonly StaticRigidObjectGrid _staticRigidObjectGrid;

        private bool _disposedValue;

        internal PhysicsManager()
        {
            _config = new PhysicsConfig();

            _physXManager = new PhysXManager();
            _physicsTree = new PhysicsTree();
            _staticRigidObjectGrid = new StaticRigidObjectGrid();

            ConsoleManager.Register(_config);
        }

        private void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    ConsoleManager.Unregister<PhysicsConfig>();

                    _staticRigidObjectGrid.Dispose();
                    _physXManager.Dispose();
                }

                _disposedValue = true;
            }
        }

        ~PhysicsManager()
        {
            Dispose(disposing: false);
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        internal void RegisterCollider(Collider collider)
        {
            _physicsTree.AddCollider(collider.Entity, collider);
        }

        internal void UnregisterCollider(Collider collider)
        {
            _physicsTree.RemoveCollider(collider.Entity);
        }

        internal RigidObject FindRigidObjectFor(Collider collider, Vector3 position)
        {
            SceneEntity entity = collider.Entity;
            do
            {
                ref PhysicsTreeNode node = ref _physicsTree.TryGetNode(entity);
                if (!Unsafe.IsNullRef(in node) && node.Object is RigidObject rigidObject)
                {
                    return rigidObject;
                }
            } while (!(entity = entity.Parent).IsNull);

            return _staticRigidObjectGrid.GetRigidObject(position);
        }

        public PhysicsConfig Config => _config;

        internal PhysXManager PhysX => _physXManager;
        public PhysicsTree PhysicsTree => _physicsTree;
        public StaticRigidObjectGrid StaticRigidObjectGrid => _staticRigidObjectGrid;
    }
}
