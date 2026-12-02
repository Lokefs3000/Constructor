using System;
using System.Runtime.CompilerServices;

namespace Interop.PhysX
{
    public unsafe struct PxScene
    {
        /// <inheritdoc cref="PhysXInterop.PxScene_release(PxScene*)" />
        public void release()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_release(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setFlag(PxScene*, PxSceneFlagbool)" />
        public void setFlag(PxSceneFlag flag, bool value)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setFlag(@this, flag, value);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getFlags(PxScene*)" />
        public PxSceneFlag getFlags()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getFlags(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setLimits(PxScene*, PxSceneLimits)" />
        public void setLimits(PxSceneLimits limits)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setLimits(@this, limits);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getLimits(PxScene*)" />
        public PxSceneLimits getLimits()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getLimits(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getPhysics(PxScene*)" />
        public PxPhysics* getPhysics()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getPhysics(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getTimestamp(PxScene*)" />
        public uint getTimestamp()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getTimestamp(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setName(PxScene*, byte*)" />
        public void setName(byte* name)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setName(@this, name);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getName(PxScene*)" />
        public byte* getName()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getName(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_addArticulation(PxScene*, PxArticulationReducedCoordinate*)" />
        public bool addArticulation(PxArticulationReducedCoordinate* articulation)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_addArticulation(@this, articulation);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_removeArticulation(PxScene*, PxArticulationReducedCoordinate*bool)" />
        public void removeArticulation(PxArticulationReducedCoordinate* articulation, bool wakeOnLostTouch = true)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_removeArticulation(@this, articulation, wakeOnLostTouch);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_addActor(PxScene*, PxActor*PxBVH*)" />
        public bool addActor(PxActor* actor, PxBVH* bvh = null)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_addActor(@this, actor, bvh);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_addActors(PxScene*, PxActor**uint)" />
        public bool addActors(PxActor** actors, uint nbActors)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_addActors(@this, actors, nbActors);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_addActors_pruningStructure(PxScene*, PxPruningStructure*)" />
        public bool addActors(PxPruningStructure* pruningStructure)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_addActors_pruningStructure(@this, pruningStructure);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_removeActor(PxScene*, PxActor*bool)" />
        public void removeActor(PxActor* actor, bool wakeOnLostTouch = true)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_removeActor(@this, actor, wakeOnLostTouch);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_removeActors(PxScene*, PxActor**uintbool)" />
        public void removeActors(PxActor** actors, uint nbActors, bool wakeOnLostTouch = true)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_removeActors(@this, actors, nbActors, wakeOnLostTouch);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_addAggregate(PxScene*, PxAggregate*)" />
        public bool addAggregate(PxAggregate* aggregate)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_addAggregate(@this, aggregate);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_removeAggregate(PxScene*, PxAggregate*bool)" />
        public void removeAggregate(PxAggregate* aggregate, bool wakeOnLostTouch = true)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_removeAggregate(@this, aggregate, wakeOnLostTouch);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_addCollection(PxScene*, PxCollection*)" />
        public bool addCollection(PxCollection* collection)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_addCollection(@this, collection);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getNbActors(PxScene*, PxActorTypeFlag)" />
        public uint getNbActors(PxActorTypeFlag types)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getNbActors(@this, types);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getActors(PxScene*, PxActorTypeFlagPxActor**uintuint)" />
        public uint getActors(PxActorTypeFlag types, PxActor** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getActors(@this, types, userBuffer, bufferSize, startIndex);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getActiveActors(PxScene*, uint*)" />
        public PxActor** getActiveActors(uint* nbActorsOut)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getActiveActors(@this, nbActorsOut);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getNbDeformableSurfaces(PxScene*)" />
        public uint getNbDeformableSurfaces()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getNbDeformableSurfaces(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getDeformableSurfaces(PxScene*, PxDeformableSurface**uintuint)" />
        public uint getDeformableSurfaces(PxDeformableSurface** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getDeformableSurfaces(@this, userBuffer, bufferSize, startIndex);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getNbDeformableVolumes(PxScene*)" />
        public uint getNbDeformableVolumes()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getNbDeformableVolumes(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getDeformableVolumes(PxScene*, PxDeformableVolume**uintuint)" />
        public uint getDeformableVolumes(PxDeformableVolume** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getDeformableVolumes(@this, userBuffer, bufferSize, startIndex);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getNbPBDParticleSystems(PxScene*)" />
        public uint getNbPBDParticleSystems()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getNbPBDParticleSystems(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getPDBParticleSystems(PxScene*, PxPBDParticleSystem**uintuint)" />
        public uint getPDBParticleSystems(PxPBDParticleSystem** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getPDBParticleSystems(@this, userBuffer, bufferSize, startIndex);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getNbArticulations(PxScene*)" />
        public uint getNbArticulations()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getNbArticulations(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getArticulations(PxScene*, PxArticulationReducedCoordinate**uintuint)" />
        public uint getArticulations(PxArticulationReducedCoordinate** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getArticulations(@this, userBuffer, bufferSize, startIndex);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getNbConstraints(PxScene*)" />
        public uint getNbConstraints()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getNbConstraints(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getConstraints(PxScene*, PxConstraint**uintuint)" />
        public uint getConstraints(PxConstraint** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getConstraints(@this, userBuffer, bufferSize, startIndex);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getNbAggregates(PxScene*)" />
        public uint getNbAggregates()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getNbAggregates(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getAggregates(PxScene*, PxAggregate**uintuint)" />
        public uint getAggregates(PxAggregate** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getAggregates(@this, userBuffer, bufferSize, startIndex);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setDominanceGroupPair(PxScene*, PxDominanceGroupPxDominanceGroupPxDominanceGroupPair)" />
        public void setDominanceGroupPair(PxDominanceGroup group1, PxDominanceGroup group2, PxDominanceGroupPair dominance)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setDominanceGroupPair(@this, group1, group2, dominance);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getDominanceGroupPair(PxScene*, PxDominanceGroupPxDominanceGroup)" />
        public PxDominanceGroupPair getDominanceGroupPair(PxDominanceGroup group1, PxDominanceGroup group2)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getDominanceGroupPair(@this, group1, group2);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getCpuDispatcher(PxScene*)" />
        public PxCpuDispatcher* getCpuDispatcher()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getCpuDispatcher(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getCudaContextManager(PxScene*)" />
        public PxCudaContextManager* getCudaContextManager()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getCudaContextManager(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_createClient(PxScene*)" />
        public PxClientID createClient()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_createClient(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setSimulationEventCallback(PxScene*, PxSimulationEventCallback*)" />
        public void setSimulationEventCallback(PxSimulationEventCallback* callback)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setSimulationEventCallback(@this, callback);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getSimulationEventCallback(PxScene*)" />
        public PxSimulationEventCallback* getSimulationEventCallback()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getSimulationEventCallback(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setContactModifyCallback(PxScene*, PxContactModifyCallback*)" />
        public void setContactModifyCallback(PxContactModifyCallback* callback)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setContactModifyCallback(@this, callback);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setCCDContactModifyCallback(PxScene*, PxCCDContactModifyCallback*)" />
        public void setCCDContactModifyCallback(PxCCDContactModifyCallback* callback)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setCCDContactModifyCallback(@this, callback);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getContactModifyCallback(PxScene*)" />
        public PxContactModifyCallback* getContactModifyCallback()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getContactModifyCallback(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getCCDContactModifyCallback(PxScene*)" />
        public PxCCDContactModifyCallback* getCCDContactModifyCallback()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getCCDContactModifyCallback(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setBroadPhaseCallback(PxScene*, PxBroadPhaseCallback*)" />
        public void setBroadPhaseCallback(PxBroadPhaseCallback* callback)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setBroadPhaseCallback(@this, callback);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getBroadPhaseCallback(PxScene*)" />
        public PxBroadPhaseCallback* getBroadPhaseCallback()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getBroadPhaseCallback(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setFilterShaderData(PxScene*, void*uint)" />
        public void setFilterShaderData(void* data, uint dataSize)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setFilterShaderData(@this, data, dataSize);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getFilterShaderData(PxScene*)" />
        public void* getFilterShaderData()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getFilterShaderData(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getFilterShaderDataSize(PxScene*)" />
        public uint getFilterShaderDataSize()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getFilterShaderDataSize(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getFilterShader(PxScene*)" />
        public PxSimulationFilterShader* getFilterShader()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getFilterShader(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getFilterCallback(PxScene*)" />
        public PxSimulationFilterCallback* getFilterCallback()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getFilterCallback(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_resetFiltering(PxScene*, PxActor*)" />
        public bool resetFiltering(PxActor* actor)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_resetFiltering(@this, actor);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_resetFiltering_shapes(PxScene*, PxRigidActor*PxShape**uint)" />
        public bool resetFiltering(PxRigidActor* actor, PxShape** shapes, uint shapeCount)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_resetFiltering_shapes(@this, actor, shapes, shapeCount);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getKinematicKinematicFilteringMode(PxScene*)" />
        public PxPairFilteringMode getKinematicKinematicFilteringMode()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getKinematicKinematicFilteringMode(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getStaticKinematicFilteringMode(PxScene*)" />
        public PxPairFilteringMode getStaticKinematicFilteringMode()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getStaticKinematicFilteringMode(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_simulate(PxScene*, floatPxBaseTask*void*uintbool)" />
        public bool simulate(float elapsedTime, PxBaseTask* completionTask = null, void* scratchMemBlock = null, uint scratchMemBlockSize = 0, bool controlSimulation = true)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_simulate(@this, elapsedTime, completionTask, scratchMemBlock, scratchMemBlockSize, controlSimulation);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_advance(PxScene*, PxBaseTask*)" />
        public bool advance(PxBaseTask* completionTask = null)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_advance(@this, completionTask);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_collide(PxScene*, floatPxBaseTask*void*uintbool)" />
        public bool collide(float elapsedTime, PxBaseTask* completionTask = null, void* scratchMemBlock = null, uint scratchMemBlockSize = 0, bool controlSimulation = true)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_collide(@this, elapsedTime, completionTask, scratchMemBlock, scratchMemBlockSize, controlSimulation);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_checkResults(PxScene*, bool)" />
        public bool checkResults(bool block = false)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_checkResults(@this, block);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_fetchCollision(PxScene*, bool)" />
        public bool fetchCollision(bool block = false)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_fetchCollision(@this, block);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_fetchResults(PxScene*, booluint*)" />
        public bool fetchResults(bool block = false, uint* errorState = null)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_fetchResults(@this, block, errorState);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_fetchResultsStart(PxScene*, PxContactPairHeader**uint*bool)" />
        public bool fetchResultsStart(PxContactPairHeader** contactPairs, uint* nbContactPairs, bool block = false)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_fetchResultsStart(@this, contactPairs, nbContactPairs, block);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_processCallbacks(PxScene*, PxBaseTask*)" />
        public void processCallbacks(PxBaseTask* continuation)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_processCallbacks(@this, continuation);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_fetchResultsFinish(PxScene*, uint*)" />
        public void fetchResultsFinish(uint* errorState = null)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_fetchResultsFinish(@this, errorState);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_fetchResultsParticleSystem(PxScene*)" />
        public void fetchResultsParticleSystem()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_fetchResultsParticleSystem(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_flushSimulation(PxScene*, bool)" />
        public void flushSimulation(bool sendPendingReports = false)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_flushSimulation(@this, sendPendingReports);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setGravity(PxScene*, PxVec3)" />
        public void setGravity(PxVec3 vec)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setGravity(@this, vec);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getGravity(PxScene*)" />
        public PxVec3 getGravity()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getGravity(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setBounceThresholdVelocity(PxScene*, float)" />
        public void setBounceThresholdVelocity(float t)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setBounceThresholdVelocity(@this, t);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getBounceThresholdVelocity(PxScene*)" />
        public float getBounceThresholdVelocity()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getBounceThresholdVelocity(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setCCDMaxPasses(PxScene*, uint)" />
        public void setCCDMaxPasses(uint ccdMaxPasses)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setCCDMaxPasses(@this, ccdMaxPasses);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getCCDMaxPasses(PxScene*)" />
        public uint getCCDMaxPasses()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getCCDMaxPasses(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setCCDMaxSeparation(PxScene*, float)" />
        public void setCCDMaxSeparation(float t)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setCCDMaxSeparation(@this, t);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getCCDMaxSeparation(PxScene*)" />
        public float getCCDMaxSeparation()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getCCDMaxSeparation(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setCCDThreshold(PxScene*, float)" />
        public void setCCDThreshold(float t)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setCCDThreshold(@this, t);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getCCDThreshold(PxScene*)" />
        public float getCCDThreshold()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getCCDThreshold(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setMaxBiasCoeffecient(PxScene*, float)" />
        public void setMaxBiasCoeffecient(float t)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setMaxBiasCoeffecient(@this, t);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getMaxBiasCoeffecient(PxScene*)" />
        public float getMaxBiasCoeffecient()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getMaxBiasCoeffecient(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setFrictionOffsetThreshold(PxScene*, float)" />
        public void setFrictionOffsetThreshold(float t)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setFrictionOffsetThreshold(@this, t);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getFrictionOffsetThreshold(PxScene*)" />
        public float getFrictionOffsetThreshold()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getFrictionOffsetThreshold(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setFrictionCorrelationDistance(PxScene*, float)" />
        public void setFrictionCorrelationDistance(float t)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setFrictionCorrelationDistance(@this, t);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getFrictionCorrelationDistance(PxScene*)" />
        public float getFrictionCorrelationDistance()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getFrictionCorrelationDistance(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getSolverType(PxScene*)" />
        public PxSolverType getSolverType()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getSolverType(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setVisualizationParameter(PxScene*, PxVisualizationParameterfloat)" />
        public bool setVisualizationParameter(PxVisualizationParameter param, float value)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_setVisualizationParameter(@this, param, value);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getVisualizationParameter(PxScene*, PxVisualizationParameter)" />
        public float getVisualizationParameter(PxVisualizationParameter paramEnum)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getVisualizationParameter(@this, paramEnum);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setVisualizationCullingBox(PxScene*, PxBounds3)" />
        public void setVisualizationCullingBox(PxBounds3 box)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setVisualizationCullingBox(@this, box);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getVisualizationCullingBox(PxScene*)" />
        public PxBounds3 getVisualizationCullingBox()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getVisualizationCullingBox(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getRenderBuffer(PxScene*)" />
        public PxRenderBuffer getRenderBuffer()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getRenderBuffer(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getSimulationStatistics(PxScene*, PxSimulationStatistics*)" />
        public void getSimulationStatistics(PxSimulationStatistics* stats)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_getSimulationStatistics(@this, stats);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getBroadPhaseType(PxScene*)" />
        public PxBroadPhaseType getBroadPhaseType()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getBroadPhaseType(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getBroadPhaseCaps(PxScene*, PxBroadPhaseCaps*)" />
        public bool getBroadPhaseCaps(PxBroadPhaseCaps* caps)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getBroadPhaseCaps(@this, caps);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getNbBroadPhaseRegions(PxScene*)" />
        public uint getNbBroadPhaseRegions()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getNbBroadPhaseRegions(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getBroadPhaseRegions(PxScene*, PxBroadPhaseRegionInfo**uintuint)" />
        public uint getBroadPhaseRegions(PxBroadPhaseRegionInfo** userBuffer, uint bufferSize, uint startIndex = 0)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getBroadPhaseRegions(@this, userBuffer, bufferSize, startIndex);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_addBroadPhaseRegions(PxScene*, PxBroadPhaseRegionbool)" />
        public uint addBroadPhaseRegions(PxBroadPhaseRegion region, bool populateRegion = false)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_addBroadPhaseRegions(@this, region, populateRegion);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_removeBroadPhaseRegion(PxScene*, uint)" />
        public bool removeBroadPhaseRegion(uint handle)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_removeBroadPhaseRegion(@this, handle);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getTaskManager(PxScene*)" />
        public PxTaskManager* getTaskManager()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getTaskManager(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_lockRead(PxScene*, byte*uint)" />
        public void lockRead(byte* file = null, uint line = 0)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_lockRead(@this, file, line);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_unlockRead(PxScene*)" />
        public void unlockRead()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_unlockRead(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_lockWrite(PxScene*, byte*uint)" />
        public void lockWrite(byte* file = null, uint line = 0)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_lockWrite(@this, file, line);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_unlockWrite(PxScene*)" />
        public void unlockWrite()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_unlockWrite(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setNbContactDataBlocks(PxScene*, uint)" />
        public void setNbContactDataBlocks(uint numBlocks)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setNbContactDataBlocks(@this, numBlocks);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getNbContactDataBlocksUsed(PxScene*)" />
        public uint getNbContactDataBlocksUsed()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getNbContactDataBlocksUsed(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getMaxNbContactDataBlocksUsed(PxScene*)" />
        public uint getMaxNbContactDataBlocksUsed()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getMaxNbContactDataBlocksUsed(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getContactReportStreamBufferSize(PxScene*)" />
        public uint getContactReportStreamBufferSize()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getContactReportStreamBufferSize(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setSolverBatchSize(PxScene*, uint)" />
        public void setSolverBatchSize(uint solverBatchSize)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setSolverBatchSize(@this, solverBatchSize);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getSolverBatchSize(PxScene*)" />
        public uint getSolverBatchSize()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getSolverBatchSize(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setSolverArticulationBatchSize(PxScene*, uint)" />
        public void setSolverArticulationBatchSize(uint solverBatchSize)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setSolverArticulationBatchSize(@this, solverBatchSize);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getSolverArticulationBatchSize(PxScene*)" />
        public uint getSolverArticulationBatchSize()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getSolverArticulationBatchSize(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getWakeCounterResetValue(PxScene*)" />
        public float getWakeCounterResetValue()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getWakeCounterResetValue(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_shiftOrigin(PxScene*, PxVec3)" />
        public void shiftOrigin(PxVec3 shift)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_shiftOrigin(@this, shift);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getScenePvdClient(PxScene*)" />
        public PxPvdSceneClient* getScenePvdClient()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getScenePvdClient(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getGpuDynamicsConfig(PxScene*)" />
        public PxGpuDynamicsMemoryConfig getGpuDynamicsConfig()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getGpuDynamicsConfig(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_getDirectGPUAPI(PxScene*)" />
        public PxDirectGPUAPI* getDirectGPUAPI()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_getDirectGPUAPI(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setDeformableSurfaceGpuPostSolveCallback(PxScene*, PxPostSolveCallback*)" />
        public void setDeformableSurfaceGpuPostSolveCallback(PxPostSolveCallback* postSolveCallback)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setDeformableSurfaceGpuPostSolveCallback(@this, postSolveCallback);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_setDeformableVolumeGpuPostSolveCallback(PxScene*, PxPostSolveCallback*)" />
        public void setDeformableVolumeGpuPostSolveCallback(PxPostSolveCallback* postSolveCallback)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_setDeformableVolumeGpuPostSolveCallback(@this, postSolveCallback);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_userData_set(PxScene*, void*)" />
        public void userData_set(void* userData)
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            PhysXInterop.PxScene_userData_set(@this, userData);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_userData_get(PxScene*)" />
        public void* userData_get()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_userData_get(@this);
        }

        /// <inheritdoc cref="PhysXInterop.PxScene_userData_ref(PxScene*)" />
        public void** userData_ref()
        {
            PxScene* @this = (PxScene*)Unsafe.AsPointer(ref Unsafe.AsRef<PxScene>(ref this));
            return PhysXInterop.PxScene_userData_ref(@this);
        }
    }
}
