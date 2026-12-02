using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using CommunityToolkit.Diagnostics;
using Interop.PhysX;
using Primary.Collections;
using Primary.Components;

namespace Primary.Physics
{
    public unsafe sealed class StaticRigidObject : RigidObject, IDisposable
    {
        private readonly PhysicsManager _physics;
        private readonly PxRigidStatic* _actor;

        private RentedSwapAndPopList<Collider> _colliders;

        private Matrix4x4 _inverseWorld;

        private bool _disposedValue;

        public StaticRigidObject()
        {
            _physics = Engine.GlobalSingleton.PhysicsManager;
            _actor = _physics.PhysX.Physics->createRigidStatic(PxTransform.Identity);
            Guard.IsTrue(_actor != null);

            _colliders = new RentedSwapAndPopList<Collider>();

            _inverseWorld = Matrix4x4.Identity;

            _actor->setActorFlag(PxActorFlag.eVISUALIZATION, true);
        }

        private void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    _actor->release();
                    _colliders.Dispose();
                }

                _disposedValue = true;
            }
        }

        ~StaticRigidObject()
        {
            Dispose(disposing: false);
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        public void SetupObject(Vector3 worldPosition)
        {
            _colliders.Dispose();

            _inverseWorld = Matrix4x4.CreateTranslation(-worldPosition);

            PxTransform transform = new PxTransform { p = worldPosition.AsPxVec3(), q = PxQuat.Identity };
            _actor->setGlobalPose(&transform);
        }

        public override void Attach(Collider collider)
        {
            if (!_colliders.Contains(collider))
            {
                _colliders.Add(collider);

                PxShape* shape = collider.PhysXShape;
                if (shape != null)
                {
                    _actor->attachShape(shape);
                }
            }
        }

        public override void Detach(Collider collider)
        {
            if (_colliders.Remove(collider))
            {
                PxShape* shape = collider.PhysXShape;
                if (shape != null)
                {
                    _actor->detachShape(shape);
                }
            }
        }

        public override void UpdateShapes()
        {
            
        }

        public override Matrix4x4 InverseWorld => _inverseWorld;
    }
}
