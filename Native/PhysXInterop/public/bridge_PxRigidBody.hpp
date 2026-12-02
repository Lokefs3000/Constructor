#pragma once

#include "../shared.hpp"
#include "../bridge_types.hpp"

extern "C"
{
	/**
	\brief Sets the pose of the center of mass relative to the actor.

	\note Changing this transform will not move the actor in the world!

	\note Setting an unrealistic center of mass which is a long way from the body can make it difficult for
	the SDK to solve constraints. Perhaps leading to instability and jittering bodies.

	\note Changing this transform will not update the linear velocity reported by getLinearVelocity() to account
	for the shift in center of mass. If the shift should be accounted for, the user should update the velocity
	using setLinearVelocity().

	<b>Default:</b> the identity transform

	\param[in] pose Mass frame offset transform relative to the actor frame. <b>Range:</b> rigid body transform.

	\see getCMassLocalPose() getLinearVelocity()
	*/
	INTEROP_API void CPxRigidBody_setCMassLocalPose(CPxRigidBody* cpp, const CPxTransform* pose);

	/**
	\brief Retrieves the center of mass pose relative to the actor frame.

	\return The center of mass pose relative to the actor frame.

	\see setCMassLocalPose()
	*/
	INTEROP_API CPxTransform CPxRigidBody_getCMassLocalPose(CPxRigidBody* cpp);

	/**
	\brief Sets the mass of a dynamic actor.

	The mass must be non-negative.

	setMass() does not update the inertial properties of the body, to change the inertia tensor
	use setMassSpaceInertiaTensor() or the PhysX extensions method #PxRigidBodyExt::updateMassAndInertia().

	\note A value of 0 is interpreted as infinite mass.
	\note Values of 0 are not permitted for instances of PxArticulationLink but are permitted for instances of PxRigidDynamic.

	<b>Default:</b> 1.0

	<b>Sleeping:</b> Does <b>NOT</b> wake the actor up automatically.

	\param[in] mass New mass value for the actor. <b>Range:</b> [0, PX_MAX_F32)

	\see getMass() setMassSpaceInertiaTensor()
	*/
	INTEROP_API void CPxRigidBody_setMass(CPxRigidBody* cpp, CPxReal mass);

	/**
	\brief Retrieves the mass of the actor.

	\note A value of 0 is interpreted as infinite mass.

	\return The mass of this actor.

	\see setMass() setMassSpaceInertiaTensor()
	*/
	INTEROP_API CPxReal CPxRigidBody_getMass(CPxRigidBody* cpp);

	/**
	\brief Retrieves the inverse mass of the actor.

	\return The inverse mass of this actor.

	\see setMass() setMassSpaceInertiaTensor()
	*/
	INTEROP_API CPxReal CPxRigidBody_getInvMass(CPxRigidBody* cpp);

	/**
	\brief Sets the inertia tensor, using a parameter specified in mass space coordinates.

	Note that such matrices are diagonal -- the passed vector is the diagonal.

	If you have a non diagonal world/actor space inertia tensor(3x3 matrix). Then you need to
	diagonalize it and set an appropriate mass space transform. See #setCMassLocalPose().

	The inertia tensor elements must be non-negative.

	\note A value of 0 in an element is interpreted as infinite inertia along that axis.
	\note Values of 0 are not permitted for instances of PxArticulationLink but are permitted for instances of PxRigidDynamic.

	<b>Default:</b> (1.0, 1.0, 1.0)

	<b>Sleeping:</b> Does <b>NOT</b> wake the actor up automatically.

	\param[in] m New mass space inertia tensor for the actor.

	\see getMassSpaceInertia() setMass() setCMassLocalPose()
	*/
	INTEROP_API void CPxRigidBody_setMassSpaceInertiaTensor(CPxRigidBody* cpp, const CPxVec3* m);

	/**
	\brief  Retrieves the diagonal inertia tensor of the actor relative to the mass coordinate frame.

	This method retrieves a mass frame inertia vector.

	\return The mass space inertia tensor of this actor.

	\note A value of 0 in an element is interpreted as infinite inertia along that axis.

	\see setMassSpaceInertiaTensor() setMass() setCMassLocalPose()
	*/
	INTEROP_API CPxVec3 CPxRigidBody_getMassSpaceInertiaTensor(CPxRigidBody* cpp);

	/**
	\brief  Retrieves the diagonal inverse inertia tensor of the actor relative to the mass coordinate frame.

	This method retrieves a mass frame inverse inertia vector.

	\note A value of 0 in an element is interpreted as infinite inertia along that axis.

	\return The mass space inverse inertia tensor of this actor.

	\see setMassSpaceInertiaTensor() setMass() setCMassLocalPose()
	*/
	INTEROP_API CPxVec3 CPxRigidBody_getMassSpaceInvInertiaTensor(CPxRigidBody* cpp);

	/**
	\brief Sets the linear damping coefficient.

	Zero represents no damping. The damping coefficient must be nonnegative.

	<b>Default:</b> 0.05 for PxArticulationLink, 0.0 for PxRigidDynamic

	\param[in] linDamp Linear damping coefficient. <b>Range:</b> [0, PX_MAX_F32)

	\see getLinearDamping() setAngularDamping()
	*/
	INTEROP_API void CPxRigidBody_setLinearDamping(CPxRigidBody* cpp, CPxReal linDamp);

	/**
	\brief Retrieves the linear damping coefficient.

	\return The linear damping coefficient associated with this actor.

	\see setLinearDamping() getAngularDamping()
	*/
	INTEROP_API CPxReal CPxRigidBody_getLinearDamping(CPxRigidBody* cpp);

	/**
	\brief Sets the angular damping coefficient.

	Zero represents no damping.

	The angular damping coefficient must be nonnegative.

	<b>Default:</b> 0.05

	\param[in] angDamp Angular damping coefficient. <b>Range:</b> [0, PX_MAX_F32)

	\see getAngularDamping() setLinearDamping()
	*/
	INTEROP_API void CPxRigidBody_setAngularDamping(CPxRigidBody* cpp, CPxReal angDamp);

	/**
	\brief Retrieves the angular damping coefficient.

	\return The angular damping coefficient associated with this actor.

	\see setAngularDamping() getLinearDamping()
	*/
	INTEROP_API CPxReal CPxRigidBody_getAngularDamping(CPxRigidBody* cpp);

	/**
	\brief Retrieves the linear velocity of an actor.

	\note It is not allowed to use this method while the simulation is running (except during PxScene::collide(),
	in PxContactModifyCallback or in contact report callbacks).

	\note The linear velocity is reported with respect to the rigid body's center of mass and not the actor frame origin.

	\return The linear velocity of the actor.

	\see PxRigidDynamic.setLinearVelocity() getAngularVelocity()
	*/
	INTEROP_API CPxVec3 CPxRigidBody_getLinearVelocity(CPxRigidBody* cpp);

	/**
	\brief Retrieves the angular velocity of the actor.

	\note It is not allowed to use this method while the simulation is running (except during PxScene::collide(),
	in PxContactModifyCallback or in contact report callbacks).

	\return The angular velocity of the actor.

	\see PxRigidDynamic.setAngularVelocity() getLinearVelocity()
	*/
	INTEROP_API CPxVec3 CPxRigidBody_getAngularVelocity(CPxRigidBody* cpp);

	/**
	\brief Lets you set the maximum linear velocity permitted for this actor.

	With this function, you can set the  maximum linear velocity permitted for this rigid body.
	Higher linear velocities are clamped to this value.

	Note: The linear velocity is clamped to the set value <i>before</i> the solver, which means that
	the limit may still be momentarily exceeded.

	\note Enforcing the limit introduces momentum into the simulation, causing potentially unphysical behavior.
		For articulation links, consider using joint damping and limits instead, which preserve momentum.

	<b>Default:</b> 100 * PxTolerancesScale::length /s for PxArticulationLink, 1e^16 lengthUnits/s for PxRigidDynamic

	\param[in] maxLinVel Max allowable linear velocity for actor. <b>Range:</b> [0, 1e^16) lengthUnits/s

	\see getMaxAngularVelocity()
	*/
	INTEROP_API void CPxRigidBody_setMaxLinearVelocity(CPxRigidBody* cpp, CPxReal maxLinVel);

	/**
	\brief Retrieves the maximum angular velocity permitted for this actor.

	\return The maximum allowed angular velocity for this actor.

	\see setMaxLinearVelocity
	*/
	INTEROP_API CPxReal CPxRigidBody_getMaxLinearVelocity(CPxRigidBody* cpp);

	/**
	\brief Lets you set the maximum angular velocity permitted for this actor.

	For various internal computations, very quickly rotating actors introduce error
	into the simulation, which leads to undesired results.

	With this function, you can set the  maximum angular velocity permitted for this rigid body.
	Higher angular velocities are clamped to this value.

	Note: The angular velocity is clamped to the set value <i>before</i> the solver, which means that
	the limit may still be momentarily exceeded.

	\note Enforcing the limit introduces momentum into the simulation, causing potentially unphysical behavior.
		For articulation links, consider using joint damping and limits instead, which preserve momentum.

	<b>Default:</b> 50.0 rad/s for PxArticulationLink, 100.0 rad/s for PxRigidDynamic

	<b>Range:</b> [0, 1e^16) rad/s

	\param[in] maxAngVel Max allowable angular velocity for actor.

	\see getMaxAngularVelocity()
	*/
	INTEROP_API void CPxRigidBody_setMaxAngularVelocity(CPxRigidBody* cpp, CPxReal maxAngVel);

	/**
	\brief Retrieves the maximum angular velocity permitted for this actor.

	\return The maximum allowed angular velocity for this actor.

	\see setMaxAngularVelocity
	*/
	INTEROP_API CPxReal CPxRigidBody_getMaxAngularVelocity(CPxRigidBody* cpp);

	/**
	\brief Retrieves the linear acceleration of an actor.

	For PxArticulationLink objects, this function is always available.

	For PxRigidDynamic actors, this function only returns valid results if PxSceneFlag::eENABLE_BODY_ACCELERATIONS is enabled.
	If that flag is not enabled, the function returns zero for PxRigidDynamic actors.

	\return The linear acceleration of the actor, or zero if PxSceneFlag::eENABLE_BODY_ACCELERATIONS is disabled and the object is a PxRigidDynamic.

	\see PxRigidBody.getAngularAcceleration() PxSceneFlag::eENABLE_BODY_ACCELERATIONS
	*/
	INTEROP_API CPxVec3 CPxRigidBody_getLinearAcceleration(CPxRigidBody* cpp);

	/**
	\brief Retrieves the angular acceleration of an actor.

	For PxArticulationLink objects, this function is always available.

	For PxRigidDynamic actors, this function only returns valid results if PxSceneFlag::eENABLE_BODY_ACCELERATIONS is enabled.
	If that flag is not enabled, the function returns zero for PxRigidDynamic actors.

	\return The angular acceleration of the actor, or zero if PxSceneFlag::eENABLE_BODY_ACCELERATIONS is disabled and the object is a PxRigidDynamic.

	\see PxRigidBody.getLinearAcceleration() PxSceneFlag::eENABLE_BODY_ACCELERATIONS
	*/
	INTEROP_API CPxVec3 CPxRigidBody_getAngularAcceleration(CPxRigidBody* cpp);

	/**
	\brief Applies a force (or impulse) defined in the global coordinate frame to the actor at its center of mass.

	<b>This will not induce a torque</b>.

	::PxForceMode determines if the force is to be conventional or impulsive.

	Each actor has an acceleration and a velocity change accumulator which are directly modified using the modes PxForceMode::eACCELERATION
	and PxForceMode::eVELOCITY_CHANGE respectively.  The modes PxForceMode::eFORCE and PxForceMode::eIMPULSE also modify these same
	accumulators and are just short hand for multiplying the vector parameter by inverse mass and then using PxForceMode::eACCELERATION and
	PxForceMode::eVELOCITY_CHANGE respectively.

	\note It is invalid to use this method if the actor has not been added to a scene already or if PxActorFlag::eDISABLE_SIMULATION is set.

	\note This method should not be used after the direct GPU API has been enabled and initialized. See #PxDirectGPUAPI for the details.

	\note The force modes PxForceMode::eIMPULSE and PxForceMode::eVELOCITY_CHANGE can not be applied to articulation links.

	\note if this is called on an articulation link, only the link is updated, not the entire articulation.

	\note see #PxRigidBodyExt::computeVelocityDeltaFromImpulse for details of how to compute the change in linear velocity that
	will arise from the application of an impulsive force, where an impulsive force is applied force multiplied by a timestep.

	\note Forces will be cleared automatically after they are applied during the next simulation step. If the forces should be retained for
	the following steps, PxRigidBodyFlag::eRETAIN_ACCELERATIONS should be raised.

	<b>Sleeping:</b> This call wakes the actor if it is sleeping, and the autowake parameter is true (default) or the force is non-zero.

	\param[in] force Force/Impulse to apply defined in the global frame.
	\param[in] mode The mode to use when applying the force/impulse(see #PxForceMode)
	\param[in] autowake Specify if the call should wake up the actor if it is currently asleep. If true and the current wake counter value
	is smaller than #PxSceneDesc::wakeCounterResetValue it will get increased to the reset value.

	\see PxForceMode addTorque
	*/
	INTEROP_API void CPxRigidBody_addForce(CPxRigidBody* cpp, const CPxVec3* force, CPxForceMode mode = CPxForceMode::eFORCE, bool autowake = true);

	/**
	\brief Applies an impulsive torque defined in the global coordinate frame to the actor.

	::PxForceMode determines if the torque is to be conventional or impulsive.

	Each actor has an angular acceleration and an angular velocity change accumulator which are directly modified using the modes
	PxForceMode::eACCELERATION and PxForceMode::eVELOCITY_CHANGE respectively.  The modes PxForceMode::eFORCE and PxForceMode::eIMPULSE
	also modify these same accumulators and are just short hand for multiplying the vector parameter by inverse inertia and then
	using PxForceMode::eACCELERATION and PxForceMode::eVELOCITY_CHANGE respectively.

	\note It is invalid to use this method if the actor has not been added to a scene already or if PxActorFlag::eDISABLE_SIMULATION is set.

	\note This method should not be used after the direct GPU API has been enabled and initialized. See #PxDirectGPUAPI for the details.

	\note The force modes PxForceMode::eIMPULSE and PxForceMode::eVELOCITY_CHANGE can not be applied to articulation links.

	\note if this called on an articulation link, only the link is updated, not the entire articulation.

	\note see #PxRigidBodyExt::computeVelocityDeltaFromImpulse for details of how to compute the change in angular velocity that
	will arise from the application of an impulsive torque, where an impulsive torque is an applied torque multiplied by a timestep.

	\note Torques will be cleared after they are applied during the next simulation step. If the Torques should be retained for the following
	steps, PxRigidBodyFlag::eRETAIN_ACCELERATIONS should be raised.

	<b>Sleeping:</b> This call wakes the actor if it is sleeping, and the autowake parameter is true (default) or the torque is non-zero.

	\param[in] torque Torque to apply defined in the global frame. <b>Range:</b> torque vector
	\param[in] mode The mode to use when applying the force/impulse(see #PxForceMode).
	\param[in] autowake Specify if the call should wake up the actor if it is currently asleep. If true and the current wake counter value
	is smaller than #PxSceneDesc::wakeCounterResetValue it will get increased to the reset value.

	\see PxForceMode addForce()
	*/
	INTEROP_API void CPxRigidBody_addTorque(CPxRigidBody* cpp, const CPxVec3* torque, CPxForceMode mode = CPxForceMode::eFORCE, bool autowake = true);

	/**
	\brief Clears the accumulated forces (sets the accumulated force back to zero).

	Each actor has an acceleration and a velocity change accumulator which are directly modified using the modes PxForceMode::eACCELERATION
	and PxForceMode::eVELOCITY_CHANGE respectively.  The modes PxForceMode::eFORCE and PxForceMode::eIMPULSE also modify these same
	accumulators (see PxRigidBody::addForce() for details); therefore the effect of calling clearForce(PxForceMode::eFORCE) is equivalent to calling
	clearForce(PxForceMode::eACCELERATION), and the effect of calling clearForce(PxForceMode::eIMPULSE) is equivalent to calling
	clearForce(PxForceMode::eVELOCITY_CHANGE).

	::PxForceMode determines if the cleared force is to be conventional or impulsive.

	\note The force modes PxForceMode::eIMPULSE and PxForceMode::eVELOCITY_CHANGE can not be applied to articulation links.

	\note This method should not be used after the direct GPU API has been enabled and initialized. See #PxDirectGPUAPI for the details.

	\note It is invalid to use this method if the actor has not been added to a scene already or if PxActorFlag::eDISABLE_SIMULATION is set.

	\param[in] mode The mode to use when clearing the force/impulse(see #PxForceMode)

	\see PxForceMode addForce
	*/
	INTEROP_API void CPxRigidBody_clearForce(CPxRigidBody* cpp, CPxForceMode mode = CPxForceMode::eFORCE);

	/**
	\brief Clears the impulsive torque defined in the global coordinate frame to the actor.

	::PxForceMode determines if the cleared torque is to be conventional or impulsive.

	Each actor has an angular acceleration and a velocity change accumulator which are directly modified using the modes PxForceMode::eACCELERATION
	and PxForceMode::eVELOCITY_CHANGE respectively.  The modes PxForceMode::eFORCE and PxForceMode::eIMPULSE also modify these same
	accumulators (see PxRigidBody::addTorque() for details); therefore the effect of calling clearTorque(PxForceMode::eFORCE) is equivalent to calling
	clearTorque(PxForceMode::eACCELERATION), and the effect of calling clearTorque(PxForceMode::eIMPULSE) is equivalent to calling
	clearTorque(PxForceMode::eVELOCITY_CHANGE).

	\note The force modes PxForceMode::eIMPULSE and PxForceMode::eVELOCITY_CHANGE can not be applied to articulation links.

	\note This method should not be used after the direct GPU API has been enabled and initialized. See #PxDirectGPUAPI for the details.

	\note It is invalid to use this method if the actor has not been added to a scene already or if PxActorFlag::eDISABLE_SIMULATION is set.

	\param[in] mode The mode to use when clearing the force/impulse(see #PxForceMode).

	\see PxForceMode addTorque
	*/
	INTEROP_API void CPxRigidBody_clearTorque(CPxRigidBody* cpp, CPxForceMode mode = CPxForceMode::eFORCE);

	/**
	\brief Sets the impulsive force and torque defined in the global coordinate frame to the actor.

	::PxForceMode determines if the cleared torque is to be conventional or impulsive.

	\note The force modes PxForceMode::eIMPULSE and PxForceMode::eVELOCITY_CHANGE can not be applied to articulation links.

	\note This method should not be used after the direct GPU API has been enabled and initialized. See #PxDirectGPUAPI for the details.

	\note It is invalid to use this method if the actor has not been added to a scene already or if PxActorFlag::eDISABLE_SIMULATION is set.

	\note Forces and torques will be cleared after they are applied during the next simulation step. If they should be retained for the following
	steps, PxRigidBodyFlag::eRETAIN_ACCELERATIONS should be raised.

	\see PxForceMode addTorque
	*/
	INTEROP_API void CPxRigidBody_setForceAndTorque(CPxRigidBody* cpp, const CPxVec3* force, const CPxVec3* torque, CPxForceMode mode = CPxForceMode::eFORCE);

	/**
	\brief Raises or clears a particular rigid body flag.

	See the list of flags #PxRigidBodyFlag

	<b>Default:</b> no flags are set

	<b>Sleeping:</b> Does <b>NOT</b> wake the actor up automatically.

	\param[in] flag		The PxRigidBody flag to raise(set) or clear. See #PxRigidBodyFlag.
	\param[in] value	The new boolean value for the flag.

	\see PxRigidBodyFlag getRigidBodyFlags()
	*/
	INTEROP_API void CPxRigidBody_setRigidBodyFlag(CPxRigidBody* cpp, CPxRigidBodyFlag flag, bool value);

	INTEROP_API void CPxRigidBody_setRigidBodyFlags(CPxRigidBody* cpp, CPxRigidBodyFlag inFlags);

	/**
	\brief Reads the PxRigidBody flags.

	See the list of flags #PxRigidBodyFlag

	\return The values of the PxRigidBody flags.

	\see PxRigidBodyFlag setRigidBodyFlag()
	*/
	INTEROP_API CPxRigidBodyFlag CPxRigidBody_getRigidBodyFlags(CPxRigidBody* cpp);

	/**
	\brief Sets the CCD minimum advance coefficient.

	The CCD minimum advance coefficient is a value in the range [0, 1] that is used to control the minimum amount of time a body is integrated when
	it has a CCD contact. The actual minimum amount of time that is integrated depends on various properties, including the relative speed and collision shapes
	of the bodies involved in the contact. From these properties, a numeric value is calculated that determines the maximum distance (and therefore maximum time)
	which these bodies could be integrated forwards that would ensure that these bodies did not pass through each-other. This value is then scaled by CCD minimum advance
	coefficient to determine the amount of time that will be consumed in the CCD pass.

	<b>Things to consider:</b>
	A large value (approaching 1) ensures that the objects will always advance some time. However, larger values increase the chances of objects gently drifting through each-other in
	scenes which the constraint solver can't converge, e.g. scenes where an object is being dragged through a wall with a constraint.
	A value of 0 ensures that the pair of objects stop at the exact time-of-impact and will not gently drift through each-other. However, with very small/thin objects initially in
	contact, this can lead to a large amount of time being dropped and increases the chances of jamming. Jamming occurs when the an object is persistently in contact with an object
	such that the time-of-impact is	0, which results in no time being advanced for those objects in that CCD pass.

	The chances of jamming can be reduced by increasing the number of CCD mass \see PxSceneDesc.ccdMaxPasses. However, increasing this number increases the CCD overhead.

	\param[in] advanceCoefficient The CCD min advance coefficient. <b>Range:</b> [0, 1] <b>Default:</b> 0.15
	*/
	INTEROP_API void CPxRigidBody_setMinCCDAdvanceCoefficient(CPxRigidBody* cpp, CPxReal advanceCoefficient);

	/**
	\brief Gets the CCD minimum advance coefficient.

	\return The value of the CCD min advance coefficient.

	\see setMinCCDAdvanceCoefficient
	*/
	INTEROP_API CPxReal CPxRigidBody_getMinCCDAdvanceCoefficient(CPxRigidBody* cpp);

	/**
	\brief Sets the maximum depenetration velocity permitted to be introduced by the solver.
	This value controls how much velocity the solver can introduce to correct for penetrations in contacts.
	\param[in] biasClamp The maximum velocity to de-penetrate by <b>Range:</b> (0, PX_MAX_F32].
	*/
	INTEROP_API void CPxRigidBody_setMaxDepenetrationVelocity(CPxRigidBody* cpp, CPxReal biasClamp);

	/**
	\brief Returns the maximum depenetration velocity the solver is permitted to introduced.
	This value controls how much velocity the solver can introduce to correct for penetrations in contacts.
	\return The maximum penetration bias applied by the solver.
	*/
	INTEROP_API CPxReal CPxRigidBody_getMaxDepenetrationVelocity(CPxRigidBody* cpp);

	/**
	\brief Sets a limit on the impulse that may be applied at a contact. The maximum impulse at a contact between two dynamic or kinematic
	bodies will be the minimum	of the two limit values. For a collision between a static and a dynamic body, the impulse is limited
	by the value for the dynamic body.

	\param[in] maxImpulse the maximum contact impulse. <b>Range:</b> [0, PX_MAX_F32] <b>Default:</b> PX_MAX_F32

	\see getMaxContactImpulse
	*/
	INTEROP_API void CPxRigidBody_setMaxContactImpulse(CPxRigidBody* cpp, CPxReal maxImpulse);

	/**
	\brief Returns the maximum impulse that may be applied at a contact.

	\return The maximum impulse that may be applied at a contact

	\see setMaxContactImpulse
	*/
	INTEROP_API CPxReal CPxRigidBody_getMaxContactImpule(CPxRigidBody* cpp);

	/**
	\brief Sets a distance scale whereby the angular influence of a contact on the normal constraint in a contact is
	zeroed if normal.cross(offset) falls below this tolerance. Rather than acting as an absolute value, this tolerance
	is scaled by the ratio rXn.dot(angVel)/normal.dot(linVel) such that contacts that have relatively larger angular velocity
	than linear normal velocity (e.g. rolling wheels) achieve larger slop values as the angular velocity increases.

	\param[in] slopCoefficient the Slop coefficient. <b>Range:</b> [0, PX_MAX_F32] <b>Default:</b> 0

	\see getContactSlopCoefficient
	*/
	INTEROP_API void CPxRigidBody_setContactSlopCoeffecient(CPxRigidBody* cpp, CPxReal slopCoefficient);

	/**
	\brief Returns the contact slop coefficient.

	\return The contact slop coefficient.

	\see setContactSlopCoefficient
	*/
	INTEROP_API CPxReal CPxRigidBody_getContactSlopCoefficient(CPxRigidBody* cpp);

	/**
	\brief Returns the island node index

	\return The island node index.
	*/
	INTEROP_API CPxNodeIndex CPxRigidBody_getInternalIslandNodeIndex(CPxRigidBody* cpp);
}