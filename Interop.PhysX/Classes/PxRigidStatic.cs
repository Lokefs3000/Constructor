using System;
using System.Runtime.CompilerServices;

namespace Interop.PhysX
{
    public unsafe struct PxRigidStatic
    {
        public byte* getConcreteTypeName()
        {
            PxRigidStatic* @this = (PxRigidStatic*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxRigidStatic_getConcreteTypeName(@this);
        }

       // public static implicit operator PxRigidActor*(PxRigidStatic* value) => (PxRigidActor*)value;
       // public static explicit operator PxRigidStatic*(PxRigidActor* value) => (PxRigidStatic*)value;

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_release(PxRigidActor*)" />
        public void release()
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxRigidActor_release(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getInternalActorIndex(PxRigidActor*)" />
        public uint getInternalActorIndex()
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxRigidActor_getInternalActorIndex(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getGlobalPose(PxRigidActor*)" />
        public PxTransform getGlobalPose()
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxRigidActor_getGlobalPose(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_setGlobalPose(PxRigidActor*, PxTransform*bool)" />
        public void setGlobalPose(PxTransform* pose, bool autowake = true)
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxRigidActor_setGlobalPose(@this, pose, autowake);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_attachShape(PxRigidActor*, PxShape*)" />
        public bool attachShape(PxShape* shape)
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxRigidActor_attachShape(@this, shape);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_detachShape(PxRigidActor*, PxShape*bool)" />
        public void detachShape(PxShape* shape, bool wakeOnLostTouch = true)
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxRigidActor_detachShape(@this, shape, wakeOnLostTouch);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getNbShapes(PxRigidActor*)" />
        public uint getNbShapes()
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxRigidActor_getNbShapes(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getShapes(PxRigidActor*, PxShape**uintuint)" />
        public uint getShapes(PxShape** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxRigidActor_getShapes(@this, userBuffer, bufferSize, startIndex);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getNbConstraints(PxRigidActor*)" />
        public uint getNbConstraints()
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxRigidActor_getNbConstraints(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRigidActor_getConstraints(PxRigidActor*, PxConstraint**uintuint)" />
        public uint getConstraints(PxConstraint** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxRigidActor* @this = (PxRigidActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxRigidActor_getConstraints(@this, userBuffer, bufferSize, startIndex);
        }

       // public static implicit operator PxActor*(PxRigidActor* value) => (PxActor*)value;
       // public static explicit operator PxRigidActor*(PxActor* value) => (PxRigidActor*)value;

        /// <inheritdoc cref="PhysXInterop.PxActor_getType(PxActor*)" />
        public PxActorType getType()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_getType(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getScene(PxActor*)" />
        public PxScene* getScene()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_getScene(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setName(PxActor*, byte*)" />
        public void setName(byte* name)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxActor_setName(@this, name);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getName(PxActor*)" />
        public byte* getName()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_getName(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getWorldBounds(PxActor*, float)" />
        public PxBounds3 getWorldBounds(float inflation = 1f)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_getWorldBounds(@this, inflation);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setActorFlag(PxActor*, PxActorFlagbool)" />
        public void setActorFlag(PxActorFlag flag, bool value)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxActor_setActorFlag(@this, flag, value);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setActorFlags(PxActor*, PxActorFlag)" />
        public void setActorFlags(PxActorFlag inFlags)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxActor_setActorFlags(@this, inFlags);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getActorFlags(PxActor*)" />
        public PxActorFlag getActorFlags()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_getActorFlags(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setDominanceGroup(PxActor*, PxDominanceGroup)" />
        public void setDominanceGroup(PxDominanceGroup dominanceGroup)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxActor_setDominanceGroup(@this, dominanceGroup);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getDominanceGroup(PxActor*)" />
        public PxDominanceGroup getDominanceGroup()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_getDominanceGroup(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setOwnerClient(PxActor*, PxClientID)" />
        public void setOwnerClient(PxClientID inClient)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxActor_setOwnerClient(@this, inClient);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getOwnerClient(PxActor*)" />
        public PxClientID getOwnerClient()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_getOwnerClient(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getAggregate(PxActor*)" />
        public PxAggregate* getAggregate()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_getAggregate(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_setEnviormentID(PxActor*, uint)" />
        public bool setEnviormentID(uint envID)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_setEnviormentID(@this, envID);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_getEnviormentID(PxActor*)" />
        public uint getEnviormentID()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_getEnviormentID(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_userData_set(PxActor*, void*)" />
        public void userData_set(void* userData)
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxActor_userData_set(@this, userData);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_userData_get(PxActor*)" />
        public void* userData_get()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_userData_get(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxActor_userData_ref(PxActor*)" />
        public void** userData_ref()
        {
            PxActor* @this = (PxActor*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxActor_userData_ref(@this);
        }

       // public static implicit operator PxBase*(PxActor* value) => (PxBase*)value;
       // public static explicit operator PxActor*(PxBase* value) => (PxActor*)value;

        /// <inheritdoc cref="PhysXInterop.PxBase_getConcreteType(PxBase*)" />
        public PxType getConcreteType()
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxBase_getConcreteType(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_setBaseFlag(PxBase*, PxBaseFlagbool)" />
        public void setBaseFlag(PxBaseFlag flag, bool value)
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxBase_setBaseFlag(@this, flag, value);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_setBaseFlags(PxBase*, PxBaseFlag)" />
        public void setBaseFlags(PxBaseFlag inFlags)
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            PhysXInterop.PxBase_setBaseFlags(@this, inFlags);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_getBaseFlags(PxBase*)" />
        public PxBaseFlag getBaseFlags()
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxBase_getBaseFlags(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_isReleasable(PxBase*)" />
        public bool isReleasable()
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxRigidStatic>(ref this));
            return PhysXInterop.PxBase_isReleasable(@this);
        }
    }
}
