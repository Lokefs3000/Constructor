using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using Interop.PhysX;
using Primary.Common;
using Primary.Components.Behaviour;
using Primary.Physics;
using Primary.Scenes.Entities;

namespace Primary.Components
{
    [Component]
    public sealed unsafe class BoxCollider : Collider, ITransformUpdateListener
    {
        private RigidObject? _currentOwner;
        private bool _isOnStaticGrid;

        [IgnoreDataMember]
        private PxShape* _shape;

        private Vector3 _halfExtents;

        private CRef<WorldTransform> _worldTransform;

        public BoxCollider()
        {
            _currentOwner = null;
            _isOnStaticGrid = false;

            _shape = null;

            _halfExtents = new Vector3(0.5f);

            _worldTransform = CRef<WorldTransform>.Null;
        }

        protected internal override void OnEarlyInit()
        {
            _physics.RegisterCollider(this);
        }

        protected internal override void OnInit()
        {
            _worldTransform = Entity.GetComponentAsCRef<WorldTransform>();
            ref WorldTransform wtComponent = ref _worldTransform.ComponentRef;

            PxBoxGeometry geometry = new PxBoxGeometry
            {
                @base = new PxGeometry { type = PxGeometryType.eBOX },
                halfExtents = Unsafe.As<Vector3, PxVec3>(ref _halfExtents)
            };

            _shape = _physics.PhysX.Physics->createShape(
                (PxGeometry*)&geometry,
                _physics.PhysX.DefaultMat,
                false,
                PhysXUtility.GetShapeFlags(_colliderUsage) | PxShapeFlag.eVISUALIZATION);

            if (_shape == null)
            {
                EngLog.Physics.Error("Failed to create box collider on entity '{e}'", Entity);
            }
            else if (wtComponent.HasHadAnyUpdates)
            {
                _currentOwner = _physics.FindRigidObjectFor(this, wtComponent.Position);
                _isOnStaticGrid = _currentOwner is StaticRigidObject;

                Vector3 centerOffset = wtComponent.Position + _centerOffset;
                if (_currentOwner != null)
                {
                    centerOffset = Vector3.Transform(centerOffset, _currentOwner.InverseWorld);
                }

                _shape->setLocalPose(new PxTransform
                {
                    p = centerOffset.AsPxVec3(),
                    q = PxQuat.Identity
                });

                _currentOwner?.Attach(this);
            }
        }

        protected internal override void OnDestroy()
        {
            _currentOwner?.Detach(this);
            _currentOwner = null;

            if (_shape != null)
            {
                _shape->release();
                _shape = null;
            }

            _physics.UnregisterCollider(this);
        }

        protected internal override void OnDisabled()
        {
            _currentOwner?.Detach(this);
        }

        protected internal override void OnEnabled()
        {
            _currentOwner?.Attach(this);
        }

        void ITransformUpdateListener.OnTransformUpdate()
        {
            ref WorldTransform wtComponent = ref _worldTransform.ComponentRef;
            if (_isOnStaticGrid)
            {
                RigidObject changedRigidObject = _physics.FindRigidObjectFor(this, wtComponent.Position);
                if (_currentOwner != changedRigidObject)
                {
                    _currentOwner?.Detach(this);
                    changedRigidObject.Attach(this);

                    _currentOwner = changedRigidObject;
                    _isOnStaticGrid = changedRigidObject is StaticRigidObject;
                }
            }

            Vector3 centerOffset = wtComponent.Position + _centerOffset;
            if (_currentOwner != null)
            {
                centerOffset = Vector3.Transform(centerOffset, _currentOwner.InverseWorld);
            }

            _shape->setLocalPose(new PxTransform
            {
                p = centerOffset.AsPxVec3(),
                q = PxQuat.Identity
            });

            _currentOwner?.UpdateShapes();
        }

        private void UpdateUsage(ColliderUsage usage)
        {
            if (_colliderUsage != usage)
            {
                bool needsShapeUpdate = (_colliderUsage ^ usage).HasFlags(ColliderUsage.Simulation);

                _colliderUsage = usage;
                _shape->setFlags(PhysXUtility.GetShapeFlags(usage));

                if (needsShapeUpdate)
                    _currentOwner?.UpdateShapes();
            }
        }

        private void UpdateCenterOffset(Vector3 centerOffset)
        {
            if (_centerOffset != centerOffset)
            {
                _centerOffset = centerOffset;

                centerOffset += _worldTransform.Position;
                if (_currentOwner != null)
                {
                    centerOffset = Vector3.Transform(centerOffset, _currentOwner.InverseWorld);
                }

                _shape->setLocalPose(new PxTransform
                {
                    p = centerOffset.AsPxVec3(),
                    q = PxQuat.Identity
                });

                _currentOwner?.Attach(this);
                _currentOwner?.UpdateShapes();
            }
        }

        private void UpdateHalfExtents(Vector3 halfExtents)
        {
            if (_halfExtents != halfExtents)
            {
                _halfExtents = halfExtents;

                PxBoxGeometry geometry = new PxBoxGeometry
                {
                    @base = new PxGeometry { type = PxGeometryType.eBOX },
                    halfExtents = Unsafe.As<Vector3, PxVec3>(ref _halfExtents)
                };

                _shape->setGeometry((PxGeometry*)&geometry);
                _currentOwner?.UpdateShapes();
            }
        }

        internal override PxShape* PhysXShape => _shape;

        public ColliderUsage Usage { get => _colliderUsage; set => UpdateUsage(value); }
        public Vector3 Offset { get => _centerOffset; set => UpdateCenterOffset(value); }
        public Vector3 HalfExtents { get => _halfExtents; set => UpdateHalfExtents(value); }
    }
}
