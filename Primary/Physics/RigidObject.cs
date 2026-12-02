using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Primary.Components;

namespace Primary.Physics
{
    public abstract class RigidObject : IPhysicsObject
    {
        public abstract void UpdateShapes();

        public abstract void Attach(Collider collider);
        public abstract void Detach(Collider collider);

        public abstract Matrix4x4 InverseWorld { get; }
    }
}
