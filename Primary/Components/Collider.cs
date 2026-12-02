using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Interop.PhysX;
using Primary.Physics;

namespace Primary.Components
{
    public abstract class Collider : EntityBehaviour, IPhysicsObject
    {
        protected readonly PhysicsManager _physics;

        protected ColliderUsage _colliderUsage;

        protected Vector3 _centerOffset;

        public Collider()
        {
            _physics = Engine.GlobalSingleton.PhysicsManager;
        }

        internal unsafe abstract PxShape* PhysXShape { get; }
    }

    [Flags]
    public enum ColliderUsage : byte
    {
        Simulation = 1 << 0,
        SceneQuery = 1 << 1,
        Trigger = 1 << 2
    }
}
