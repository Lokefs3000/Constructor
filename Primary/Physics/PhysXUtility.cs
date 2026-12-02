using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Interop.PhysX;
using Primary.Common;
using Primary.Components;

namespace Primary.Physics
{
    internal static class PhysXUtility
    {
        public static PxShapeFlag GetShapeFlags(ColliderUsage usage)
        {
            PxShapeFlag flags = 0;

            if (usage.HasFlags(ColliderUsage.Simulation))
                flags |= PxShapeFlag.eSIMULATION_SHAPE;
            if (usage.HasFlags(ColliderUsage.SceneQuery))
                flags |= PxShapeFlag.eSCENE_QUERY_SHAPE;
            if (usage.HasFlags(ColliderUsage.Trigger))
                flags |= PxShapeFlag.eTRIGGER_SHAPE;

            return flags;
        }
    }

    internal static class PhysXExtensions_PxTransform
    {
        extension(PxTransform @this)
        {
            public static PxTransform Identity => new PxTransform { p = PxVec3.Zero, q = PxQuat.Identity };
        }
    }

    internal static class PhysXExtensions_PxVec3
    {
        extension(PxVec3 @this)
        {
            public Vector3 AsVector3()
            {
                return Unsafe.As<PxVec3, Vector3>(ref @this);
            }

            public static PxVec3 Zero => new PxVec3 { x = 0.0f, y = 0.0f, z = 0.0f };
            public static PxVec3 One => new PxVec3 { x = 1.0f, y = 1.0f, z = 1.0f };
        }
    }

    internal static class PhysXExtensions_PxQuat
    {
        extension(PxQuat @this)
        {
            public Quaternion AsQuaternion()
            {
                return Unsafe.As<PxQuat, Quaternion>(ref @this);
            }

            public static PxQuat Identity => new PxQuat { x = 0.0f, y = 0.0f, z = 0.0f, w = 1.0f };
        }
    }

    internal static class PhysXExtensions_Vector3
    {
        extension(Vector3 @this)
        {
            public PxVec3 AsPxVec3()
            {
                return Unsafe.As<Vector3, PxVec3>(ref @this);
            }
        }
    }

    internal static class PhysXExtensions_Quaternion
    {
        extension(Quaternion @this)
        {
            public PxQuat AsPxQuat()
            {
                return Unsafe.As<Quaternion, PxQuat>(ref @this);
            }
        }
    }
}
