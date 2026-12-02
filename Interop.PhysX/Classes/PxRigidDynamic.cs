using System;
using System.Runtime.CompilerServices;

namespace Interop.PhysX
{
    public unsafe struct PxRigidDynamic
    {
        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_setKinematicTarget(PxRigidDynamic*, PxTransform*)" />
        public void setKinematicTarget(PxTransform* destination)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_setKinematicTarget(@this, destination);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getKinematicTarget(PxRigidDynamic*, PxTransform*)" />
        public bool getKinematicTarget(PxTransform* target)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_getKinematicTarget(@this, target);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_isSleeping(PxRigidDynamic*)" />
        public bool isSleeping()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_isSleeping(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_setSleepThreshold(PxRigidDynamic*, float)" />
        public void setSleepThreshold(float threshold)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_setSleepThreshold(@this, threshold);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getSleepThreshold(PxRigidDynamic*)" />
        public float getSleepThreshold()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_getSleepThreshold(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_setStabilizationThreshold(PxRigidDynamic*, float)" />
        public void setStabilizationThreshold(float threshold)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_setStabilizationThreshold(@this, threshold);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getStabilizationThreshold(PxRigidDynamic*)" />
        public float getStabilizationThreshold()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_getStabilizationThreshold(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_setWakeCounter(PxRigidDynamic*, float)" />
        public void setWakeCounter(float wakeCounterValue)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_setWakeCounter(@this, wakeCounterValue);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getWakeCounter(PxRigidDynamic*)" />
        public float getWakeCounter()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_getWakeCounter(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_wakeUp(PxRigidDynamic*)" />
        public void wakeUp()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_wakeUp(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_putToSleep(PxRigidDynamic*)" />
        public void putToSleep()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_putToSleep(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getRigidDynamicLockFlags(PxRigidDynamic*)" />
        public PxRigidDynamicLockFlag getRigidDynamicLockFlags()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_getRigidDynamicLockFlags(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_setRigidDynamicLockFlag(PxRigidDynamic*, PxRigidDynamicLockFlagbool)" />
        public void setRigidDynamicLockFlag(PxRigidDynamicLockFlag flag, bool value)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_setRigidDynamicLockFlag(@this, flag, value);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_setRigidDynamicLockFlags(PxRigidDynamic*, PxRigidDynamicLockFlag)" />
        public void setRigidDynamicLockFlags(PxRigidDynamicLockFlag flags)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_setRigidDynamicLockFlags(@this, flags);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getLinearVelocity(PxRigidDynamic*)" />
        public PxVec3 getLinearVelocity()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_getLinearVelocity(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_setLinearVelocity(PxRigidDynamic*, PxVec3*bool)" />
        public void setLinearVelocity(PxVec3* linVel, bool autowake = true)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_setLinearVelocity(@this, linVel, autowake);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getAngularVelocity(PxRigidDynamic*)" />
        public PxVec3 getAngularVelocity()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_getAngularVelocity(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_setAngularVelocity(PxRigidDynamic*, PxVec3*bool)" />
        public void setAngularVelocity(PxVec3* angVel, bool autowake = true)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_setAngularVelocity(@this, angVel, autowake);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_setSolverIterationCounts(PxRigidDynamic*, uintuint)" />
        public void setSolverIterationCounts(uint minPositionIters, uint minVelocityIters = 1)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_setSolverIterationCounts(@this, minPositionIters, minVelocityIters);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getSolverIterationCounts(PxRigidDynamic*, uint*uint*)" />
        public void getSolverIterationCounts(uint* minPositionIters, uint* minVelocityIters)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_getSolverIterationCounts(@this, minPositionIters, minVelocityIters);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getContactReportThreshold(PxRigidDynamic*)" />
        public float getContactReportThreshold()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_getContactReportThreshold(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_setContactReportThreshold(PxRigidDynamic*, float)" />
        public void setContactReportThreshold(float threshold)
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidDynamic_setContactReportThreshold(@this, threshold);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getGPUIndex(PxRigidDynamic*)" />
        public PxRigidDynamicGPUIndex getGPUIndex()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_getGPUIndex(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidDynamic_getConcreteTypeName(PxRigidDynamic*)" />
        public byte* getConcreteTypeName()
        {
            PxRigidDynamic* @this = (PxRigidDynamic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidDynamic_getConcreteTypeName(@this);
        }

       // public static implicit operator PxRigidBody*(PxRigidDynamic* value) => (PxRigidBody*)value;
       // public static explicit operator PxRigidDynamic*(PxRigidBody* value) => (PxRigidDynamic*)value;

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setCMassLocalPose(PxRigidBody*, PxTransform*)" />
        public void setCMassLocalPose(PxTransform* pose)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setCMassLocalPose(@this, pose);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getCMassLocalPose(PxRigidBody*)" />
        public PxTransform getCMassLocalPose()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getCMassLocalPose(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setMass(PxRigidBody*, float)" />
        public void setMass(float mass)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setMass(@this, mass);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getMass(PxRigidBody*)" />
        public float getMass()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getMass(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getInvMass(PxRigidBody*)" />
        public float getInvMass()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getInvMass(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setMassSpaceInertiaTensor(PxRigidBody*, PxVec3*)" />
        public void setMassSpaceInertiaTensor(PxVec3* m)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setMassSpaceInertiaTensor(@this, m);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getMassSpaceInertiaTensor(PxRigidBody*)" />
        public PxVec3 getMassSpaceInertiaTensor()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getMassSpaceInertiaTensor(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getMassSpaceInvInertiaTensor(PxRigidBody*)" />
        public PxVec3 getMassSpaceInvInertiaTensor()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getMassSpaceInvInertiaTensor(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setLinearDamping(PxRigidBody*, float)" />
        public void setLinearDamping(float linDamp)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setLinearDamping(@this, linDamp);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getLinearDamping(PxRigidBody*)" />
        public float getLinearDamping()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getLinearDamping(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setAngularDamping(PxRigidBody*, float)" />
        public void setAngularDamping(float angDamp)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setAngularDamping(@this, angDamp);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getAngularDamping(PxRigidBody*)" />
        public float getAngularDamping()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getAngularDamping(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setMaxLinearVelocity(PxRigidBody*, float)" />
        public void setMaxLinearVelocity(float maxLinVel)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setMaxLinearVelocity(@this, maxLinVel);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getMaxLinearVelocity(PxRigidBody*)" />
        public float getMaxLinearVelocity()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getMaxLinearVelocity(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setMaxAngularVelocity(PxRigidBody*, float)" />
        public void setMaxAngularVelocity(float maxAngVel)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setMaxAngularVelocity(@this, maxAngVel);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getMaxAngularVelocity(PxRigidBody*)" />
        public float getMaxAngularVelocity()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getMaxAngularVelocity(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getLinearAcceleration(PxRigidBody*)" />
        public PxVec3 getLinearAcceleration()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getLinearAcceleration(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getAngularAcceleration(PxRigidBody*)" />
        public PxVec3 getAngularAcceleration()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getAngularAcceleration(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_addForce(PxRigidBody*, PxVec3*PxForceModebool)" />
        public void addForce(PxVec3* force, PxForceMode mode = PxForceMode.eFORCE, bool autowake = true)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_addForce(@this, force, mode, autowake);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_addTorque(PxRigidBody*, PxVec3*PxForceModebool)" />
        public void addTorque(PxVec3* torque, PxForceMode mode = PxForceMode.eFORCE, bool autowake = true)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_addTorque(@this, torque, mode, autowake);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_clearForce(PxRigidBody*, PxForceMode)" />
        public void clearForce(PxForceMode mode = PxForceMode.eFORCE)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_clearForce(@this, mode);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_clearTorque(PxRigidBody*, PxForceMode)" />
        public void clearTorque(PxForceMode mode = PxForceMode.eFORCE)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_clearTorque(@this, mode);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setForceAndTorque(PxRigidBody*, PxVec3*PxVec3*PxForceMode)" />
        public void setForceAndTorque(PxVec3* force, PxVec3* torque, PxForceMode mode = PxForceMode.eFORCE)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setForceAndTorque(@this, force, torque, mode);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setRigidBodyFlag(PxRigidBody*, PxRigidBodyFlagbool)" />
        public void setRigidBodyFlag(PxRigidBodyFlag flag, bool value)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setRigidBodyFlag(@this, flag, value);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setRigidBodyFlags(PxRigidBody*, PxRigidBodyFlag)" />
        public void setRigidBodyFlags(PxRigidBodyFlag inFlags)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setRigidBodyFlags(@this, inFlags);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getRigidBodyFlags(PxRigidBody*)" />
        public PxRigidBodyFlag getRigidBodyFlags()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getRigidBodyFlags(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setMinCCDAdvanceCoefficient(PxRigidBody*, float)" />
        public void setMinCCDAdvanceCoefficient(float advanceCoefficient)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setMinCCDAdvanceCoefficient(@this, advanceCoefficient);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getMinCCDAdvanceCoefficient(PxRigidBody*)" />
        public float getMinCCDAdvanceCoefficient()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getMinCCDAdvanceCoefficient(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setMaxDepenetrationVelocity(PxRigidBody*, float)" />
        public void setMaxDepenetrationVelocity(float biasClamp)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setMaxDepenetrationVelocity(@this, biasClamp);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getMaxDepenetrationVelocity(PxRigidBody*)" />
        public float getMaxDepenetrationVelocity()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getMaxDepenetrationVelocity(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setMaxContactImpulse(PxRigidBody*, float)" />
        public void setMaxContactImpulse(float maxImpulse)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setMaxContactImpulse(@this, maxImpulse);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getMaxContactImpule(PxRigidBody*)" />
        public float getMaxContactImpule()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getMaxContactImpule(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_setContactSlopCoeffecient(PxRigidBody*, float)" />
        public void setContactSlopCoeffecient(float slopCoefficient)
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidBody_setContactSlopCoeffecient(@this, slopCoefficient);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getContactSlopCoefficient(PxRigidBody*)" />
        public float getContactSlopCoefficient()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getContactSlopCoefficient(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidBody_getInternalIslandNodeIndex(PxRigidBody*)" />
        public PxNodeIndex getInternalIslandNodeIndex()
        {
            PxRigidBody* @this = (PxRigidBody*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidBody_getInternalIslandNodeIndex(@this);
        }

       // public static implicit operator PxRigidActor*(PxRigidBody* value) => (PxRigidActor*)value;
       // public static explicit operator PxRigidBody*(PxRigidActor* value) => (PxRigidBody*)value;

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_release(PxRigidActor*)" />
        public void release()
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidActor_release(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getInternalActorIndex(PxRigidActor*)" />
        public uint getInternalActorIndex()
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidActor_getInternalActorIndex(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getGlobalPose(PxRigidActor*)" />
        public PxTransform getGlobalPose()
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidActor_getGlobalPose(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_setGlobalPose(PxRigidActor*, PxTransform*bool)" />
        public void setGlobalPose(PxTransform* pose, bool autowake = true)
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidActor_setGlobalPose(@this, pose, autowake);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_attachShape(PxRigidActor*, PxShape*)" />
        public bool attachShape(PxShape* shape)
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidActor_attachShape(@this, shape);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_detachShape(PxRigidActor*, PxShape*bool)" />
        public void detachShape(PxShape* shape, bool wakeOnLostTouch = true)
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxRigidActor_detachShape(@this, shape, wakeOnLostTouch);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getNbShapes(PxRigidActor*)" />
        public uint getNbShapes()
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidActor_getNbShapes(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getShapes(PxRigidActor*, PxShape**uintuint)" />
        public uint getShapes(PxShape** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidActor_getShapes(@this, userBuffer, bufferSize, startIndex);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getNbConstraints(PxRigidActor*)" />
        public uint getNbConstraints()
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidActor_getNbConstraints(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getConstraints(PxRigidActor*, PxConstraint**uintuint)" />
        public uint getConstraints(PxConstraint** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxRigidActor_getConstraints(@this, userBuffer, bufferSize, startIndex);
        }

       // public static implicit operator PxActor*(PxRigidActor* value) => (PxActor*)value;
       // public static explicit operator PxRigidActor*(PxActor* value) => (PxRigidActor*)value;

        /// <inheritdoc cref="PhysXInterop.PxActor_getType(PxActor*)" />
        public PxActorType getType()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_getType(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getScene(PxActor*)" />
        public PxScene* getScene()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_getScene(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setName(PxActor*, byte*)" />
        public void setName(byte* name)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxActor_setName(@this, name);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getName(PxActor*)" />
        public byte* getName()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_getName(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getWorldBounds(PxActor*, float)" />
        public PxBounds3 getWorldBounds(float inflation = 1f)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_getWorldBounds(@this, inflation);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setActorFlag(PxActor*, PxActorFlagbool)" />
        public void setActorFlag(PxActorFlag flag, bool value)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxActor_setActorFlag(@this, flag, value);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setActorFlags(PxActor*, PxActorFlag)" />
        public void setActorFlags(PxActorFlag inFlags)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxActor_setActorFlags(@this, inFlags);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getActorFlags(PxActor*)" />
        public PxActorFlag getActorFlags()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_getActorFlags(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setDominanceGroup(PxActor*, PxDominanceGroup)" />
        public void setDominanceGroup(PxDominanceGroup dominanceGroup)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxActor_setDominanceGroup(@this, dominanceGroup);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getDominanceGroup(PxActor*)" />
        public PxDominanceGroup getDominanceGroup()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_getDominanceGroup(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setOwnerClient(PxActor*, PxClientID)" />
        public void setOwnerClient(PxClientID inClient)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxActor_setOwnerClient(@this, inClient);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getOwnerClient(PxActor*)" />
        public PxClientID getOwnerClient()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_getOwnerClient(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getAggregate(PxActor*)" />
        public PxAggregate* getAggregate()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_getAggregate(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setEnviormentID(PxActor*, uint)" />
        public bool setEnviormentID(uint envID)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_setEnviormentID(@this, envID);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getEnviormentID(PxActor*)" />
        public uint getEnviormentID()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_getEnviormentID(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_userData_set(PxActor*, void*)" />
        public void userData_set(void* userData)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxActor_userData_set(@this, userData);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_userData_get(PxActor*)" />
        public void* userData_get()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_userData_get(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_userData_ref(PxActor*)" />
        public void** userData_ref()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxActor_userData_ref(@this);
        }

       // public static implicit operator PxBase*(PxActor* value) => (PxBase*)value;
       // public static explicit operator PxActor*(PxBase* value) => (PxActor*)value;

        /// <inheritdoc cref="PhysXInterop.PxBase_getConcreteType(PxBase*)" />
        public PxType getConcreteType()
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxBase_getConcreteType(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_setBaseFlag(PxBase*, PxBaseFlagbool)" />
        public void setBaseFlag(PxBaseFlag flag, bool value)
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxBase_setBaseFlag(@this, flag, value);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_setBaseFlags(PxBase*, PxBaseFlag)" />
        public void setBaseFlags(PxBaseFlag inFlags)
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            PhysXInterop.PxBase_setBaseFlags(@this, inFlags);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_getBaseFlags(PxBase*)" />
        public PxBaseFlag getBaseFlags()
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxBase_getBaseFlags(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_isReleasable(PxBase*)" />
        public bool isReleasable()
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidDynamic>(ref this));
            return PhysXInterop.PxBase_isReleasable(@this);
        }
    }
}
