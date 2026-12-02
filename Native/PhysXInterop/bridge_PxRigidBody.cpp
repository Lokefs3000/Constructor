#include "pch.h"

#include "bridge_types.hpp"
#include "bridge_conversions.hpp"

#include "public/bridge_PxRigidBody.hpp"

#include <PxPhysicsAPI.h>

extern "C"
{
#define THIS GET(physx::PxRigidBody, cpp)

	void CPxRigidBody_setCMassLocalPose(CPxRigidBody* cpp, const CPxTransform* pose)
	{
		THIS->setCMassLocalPose(getTransformNative(*pose));
	}

	CPxTransform CPxRigidBody_getCMassLocalPose(CPxRigidBody* cpp)
	{
		return getTransformAliased(THIS->getCMassLocalPose());
	}

	void CPxRigidBody_setMass(CPxRigidBody* cpp, CPxReal mass)
	{
		THIS->setMass(mass);
	}

	CPxReal CPxRigidBody_getMass(CPxRigidBody* cpp)
	{
		return THIS->getMass();
	}

	CPxReal CPxRigidBody_getInvMass(CPxRigidBody* cpp)
	{
		return THIS->getInvMass();
	}

	void CPxRigidBody_setMassSpaceInertiaTensor(CPxRigidBody* cpp, const CPxVec3* m)
	{
		THIS->setMassSpaceInertiaTensor(getVec3Native(*m));
	}

	CPxVec3 CPxRigidBody_getMassSpaceInertiaTensor(CPxRigidBody* cpp)
	{
		return getVec3Aliased(THIS->getMassSpaceInertiaTensor());
	}

	CPxVec3 CPxRigidBody_getMassSpaceInvInertiaTensor(CPxRigidBody* cpp)
	{
		return getVec3Aliased(THIS->getMassSpaceInvInertiaTensor());
	}

	void CPxRigidBody_setLinearDamping(CPxRigidBody* cpp, CPxReal linDamp)
	{
		THIS->setLinearDamping(linDamp);
	}

	CPxReal CPxRigidBody_getLinearDamping(CPxRigidBody* cpp)
	{
		return THIS->getLinearDamping();
	}

	void CPxRigidBody_setAngularDamping(CPxRigidBody* cpp, CPxReal angDamp)
	{
		THIS->setAngularDamping(angDamp);
	}

	CPxReal CPxRigidBody_getAngularDamping(CPxRigidBody* cpp)
	{
		return THIS->getAngularDamping();
	}

	CPxVec3 CPxRigidBody_getLinearVelocity(CPxRigidBody* cpp)
	{
		return getVec3Aliased(THIS->getLinearVelocity());
	}

	CPxVec3 CPxRigidBody_getAngularVelocity(CPxRigidBody* cpp)
	{
		return getVec3Aliased(THIS->getAngularVelocity());
	}

	void CPxRigidBody_setMaxLinearVelocity(CPxRigidBody* cpp, CPxReal maxLinVel)
	{
		THIS->setMaxLinearVelocity(maxLinVel);
	}

	CPxReal CPxRigidBody_getMaxLinearVelocity(CPxRigidBody* cpp)
	{
		return THIS->getMaxLinearVelocity();
	}

	void CPxRigidBody_setMaxAngularVelocity(CPxRigidBody* cpp, CPxReal maxAngVel)
	{
		THIS->setMaxAngularVelocity(maxAngVel);
	}

	CPxReal CPxRigidBody_getMaxAngularVelocity(CPxRigidBody* cpp)
	{
		return THIS->getMaxAngularVelocity();
	}

	CPxVec3 CPxRigidBody_getLinearAcceleration(CPxRigidBody* cpp)
	{
		return getVec3Aliased(THIS->getLinearAcceleration());
	}

	CPxVec3 CPxRigidBody_getAngularAcceleration(CPxRigidBody* cpp)
	{
		return getVec3Aliased(THIS->getAngularAcceleration());
	}

	void CPxRigidBody_addForce(CPxRigidBody* cpp, const CPxVec3* force, CPxForceMode mode, bool autowake)
	{
		THIS->addForce(getVec3Native(*force), CHANGE(physx::PxForceMode::Enum, mode), autowake);
	}

	void CPxRigidBody_addTorque(CPxRigidBody* cpp, const CPxVec3* torque, CPxForceMode mode, bool autowake)
	{
		THIS->addTorque(getVec3Native(*torque), CHANGE(physx::PxForceMode::Enum, mode), autowake);
	}

	void CPxRigidBody_clearForce(CPxRigidBody* cpp, CPxForceMode mode)
	{
		THIS->clearForce(CHANGE(physx::PxForceMode::Enum, mode));
	}

	void CPxRigidBody_clearTorque(CPxRigidBody* cpp, CPxForceMode mode)
	{
		THIS->clearTorque(CHANGE(physx::PxForceMode::Enum, mode));
	}

	void CPxRigidBody_setForceAndTorque(CPxRigidBody* cpp, const CPxVec3* force, const CPxVec3* torque, CPxForceMode mode)
	{
		THIS->setForceAndTorque(getVec3Native(*force), getVec3Native(*torque), CHANGE(physx::PxForceMode::Enum, mode));
	}

	void CPxRigidBody_setRigidBodyFlag(CPxRigidBody* cpp, CPxRigidBodyFlag flag, bool value)
	{
		THIS->setRigidBodyFlag(CHANGE(physx::PxRigidBodyFlag::Enum, flag), value);
	}

	void CPxRigidBody_setRigidBodyFlags(CPxRigidBody* cpp, CPxRigidBodyFlag inFlags)
	{
		THIS->setRigidBodyFlags(CHANGE(physx::PxRigidBodyFlag::Enum, inFlags));
	}

	CPxRigidBodyFlag CPxRigidBody_getRigidBodyFlags(CPxRigidBody* cpp)
	{
		return (CPxRigidBodyFlag)(physx::PxU16)THIS->getRigidBodyFlags();
	}

	void CPxRigidBody_setMinCCDAdvanceCoefficient(CPxRigidBody* cpp, CPxReal advanceCoefficient)
	{
		THIS->setMinCCDAdvanceCoefficient(advanceCoefficient);
	}

	CPxReal CPxRigidBody_getMinCCDAdvanceCoefficient(CPxRigidBody* cpp)
	{
		return THIS->getMinCCDAdvanceCoefficient();
	}

	void CPxRigidBody_setMaxDepenetrationVelocity(CPxRigidBody* cpp, CPxReal biasClamp)
	{
		THIS->setMaxDepenetrationVelocity(biasClamp);
	}

	CPxReal CPxRigidBody_getMaxDepenetrationVelocity(CPxRigidBody* cpp)
	{
		return THIS->getMaxDepenetrationVelocity();
	}

	void CPxRigidBody_setMaxContactImpulse(CPxRigidBody* cpp, CPxReal maxImpulse)
	{
		THIS->setMaxContactImpulse(maxImpulse);
	}

	CPxReal CPxRigidBody_getMaxContactImpule(CPxRigidBody* cpp)
	{
		return THIS->getMaxContactImpulse();
	}

	void CPxRigidBody_setContactSlopCoeffecient(CPxRigidBody* cpp, CPxReal slopCoefficient)
	{
		THIS->setContactSlopCoefficient(slopCoefficient);
	}

	CPxReal CPxRigidBody_getContactSlopCoefficient(CPxRigidBody* cpp)
	{
		return THIS->getContactSlopCoefficient();
	}

	CPxNodeIndex CPxRigidBody_getInternalIslandNodeIndex(CPxRigidBody* cpp)
	{
		return getNodeIndexAliased(THIS->getInternalIslandNodeIndex());
	}
}
