using System;

namespace Interop.PhysX
{
    public enum PxRigidBodyFlag : ushort
    {
        eKINEMATIC = 1,
        eUSE_KINEMATIC_TARGET_FOR_SCENE_QUERIES = 2,
        eENABLE_CCD = 4,
        eENABLE_CCD_FRICTION = 8,
        eENABLE_SPECULATIVE_CCD = 16,
        eENABLE_POSE_INTEGRATION_PREVIEW = 32,
        eENABLE_CCD_MAX_CONTACT_IMPULSE = 64,
        eRETAIN_ACCELERATIONS = 128,
        eFORCE_KINE_KINE_NOTIFICATIONS = 256,
        eFORCE_STATIC_KINE_NOTIFICATIONS = 512,
        eENABLE_GYROSCOPIC_FORCES = 1024,
        eRESERVED = 32768
    }
}
