using System;
using System.Runtime.CompilerServices;

namespace Interop.PhysX
{
    public unsafe struct PxMaterial
    {
        /// <inheritdoc cref="PhysXInterop.PxMaterial_setDynamicFriction(PxMaterial*, float)" />
        public void setDynamicFriction(float coef)
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxMaterial_setDynamicFriction(@this, coef);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_getDynamicFriction(PxMaterial*)" />
        public float getDynamicFriction()
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxMaterial_getDynamicFriction(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_setStaticFriction(PxMaterial*, float)" />
        public void setStaticFriction(float coef)
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxMaterial_setStaticFriction(@this, coef);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_getStaticFriction(PxMaterial*)" />
        public float getStaticFriction()
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxMaterial_getStaticFriction(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_setRestitution(PxMaterial*, float)" />
        public void setRestitution(float rest)
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxMaterial_setRestitution(@this, rest);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_getRestitution(PxMaterial*)" />
        public float getRestitution()
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxMaterial_getRestitution(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_setDamping(PxMaterial*, float)" />
        public void setDamping(float damping)
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxMaterial_setDamping(@this, damping);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_getDamping(PxMaterial*)" />
        public float getDamping()
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxMaterial_getDamping(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_setFlag(PxMaterial*, PxMaterialFlagbool)" />
        public void setFlag(PxMaterialFlag flag, bool b)
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxMaterial_setFlag(@this, flag, b);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_setFlags(PxMaterial*, PxMaterialFlag)" />
        public void setFlags(PxMaterialFlag flags)
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxMaterial_setFlags(@this, flags);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_getFlags(PxMaterial*)" />
        public PxMaterialFlag getFlags()
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxMaterial_getFlags(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_setFrictionCombineMode(PxMaterial*, PxCombineMode)" />
        public void setFrictionCombineMode(PxCombineMode combMode)
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxMaterial_setFrictionCombineMode(@this, combMode);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_getFrictionCombineMode(PxMaterial*)" />
        public PxCombineMode getFrictionCombineMode()
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxMaterial_getFrictionCombineMode(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_setRestitutionCombineMode(PxMaterial*, PxCombineMode)" />
        public void setRestitutionCombineMode(PxCombineMode combMode)
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxMaterial_setRestitutionCombineMode(@this, combMode);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_getRestitutionCombineMode(PxMaterial*)" />
        public PxCombineMode getRestitutionCombineMode()
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxMaterial_getRestitutionCombineMode(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_setDampingCombineMode(PxMaterial*, PxCombineMode)" />
        public void setDampingCombineMode(PxCombineMode combMode)
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxMaterial_setDampingCombineMode(@this, combMode);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_getDampingCombineMode(PxMaterial*)" />
        public PxCombineMode getDampingCombineMode()
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxMaterial_getDampingCombineMode(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxMaterial_getConcreteTypeName(PxMaterial*)" />
        public byte* getConcreteTypeName()
        {
            PxMaterial* @this = (PxMaterial*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxMaterial_getConcreteTypeName(@this);
        }

       // public static implicit operator PxBaseMaterial*(PxMaterial* value) => (PxBaseMaterial*)value;
       // public static explicit operator PxMaterial*(PxBaseMaterial* value) => (PxMaterial*)value;

       // public static implicit operator PxRefCounted*(PxBaseMaterial* value) => (PxRefCounted*)value;
       // public static explicit operator PxBaseMaterial*(PxRefCounted* value) => (PxBaseMaterial*)value;

        /// <inheritdoc cref="PhysXInterop.PxRefCounted_release(PxRefCounted*)" />
        public void release()
        {
            PxRefCounted* @this = (PxRefCounted*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxRefCounted_release(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRefCounted_getReferenceCount(PxRefCounted*)" />
        public uint getReferenceCount()
        {
            PxRefCounted* @this = (PxRefCounted*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxRefCounted_getReferenceCount(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxRefCounted_acquireReference(PxRefCounted*)" />
        public void acquireReference()
        {
            PxRefCounted* @this = (PxRefCounted*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxRefCounted_acquireReference(@this);
        }

       // public static implicit operator PxBase*(PxRefCounted* value) => (PxBase*)value;
       // public static explicit operator PxRefCounted*(PxBase* value) => (PxRefCounted*)value;

        /// <inheritdoc cref="PhysXInterop.PxBase_getConcreteType(PxBase*)" />
        public PxType getConcreteType()
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxBase_getConcreteType(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_setBaseFlag(PxBase*, PxBaseFlagbool)" />
        public void setBaseFlag(PxBaseFlag flag, bool value)
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxBase_setBaseFlag(@this, flag, value);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_setBaseFlags(PxBase*, PxBaseFlag)" />
        public void setBaseFlags(PxBaseFlag inFlags)
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            PhysXInterop.PxBase_setBaseFlags(@this, inFlags);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_getBaseFlags(PxBase*)" />
        public PxBaseFlag getBaseFlags()
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxBase_getBaseFlags(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxBase_isReleasable(PxBase*)" />
        public bool isReleasable()
        {
            PxBase* @this = (PxBase*)Unsafe.AsPointer(ref Unsafe.AsRef<PxMaterial>(ref this));
            return PhysXInterop.PxBase_isReleasable(@this);
        }
    }
}
