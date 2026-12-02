using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using Arch.Core;
using Arch.Core.Extensions;
using CommunityToolkit.Diagnostics;
using Microsoft.Extensions.DependencyModel;
using Primary.Collections;
using Primary.Common;
using Primary.Components;
using Primary.Scenes.Entities;
using Primary.Scripting;

namespace Primary.Scenes.Components
{
    public sealed class SceneEntityManager
    {
        private static readonly WeakReference s_instance = new WeakReference(null);

        private bool _hasModifiedRegistry;

        private readonly ComponentRegistry _registry;
        private readonly ComponentDependencyGraph _dependencyGraph;
        private readonly RelationshipManager _relationshipManager;
        private readonly ComponentCallbacks _callbacks;
        private readonly BehaviourManager _behaviourManager;

        private readonly ComponentReferences _componentReferences;

        private HashSet<SceneEntity> _entitiesToRemove;

        private EntityEvents _events;

        internal SceneEntityManager()
        {
            s_instance.Target = this;

            _hasModifiedRegistry = false;

            _registry = new ComponentRegistry(this);
            _dependencyGraph = new ComponentDependencyGraph(_registry);
            _relationshipManager = new RelationshipManager();
            _callbacks = new ComponentCallbacks();
            _behaviourManager = new BehaviourManager();

            _componentReferences = new ComponentReferences();

            _entitiesToRemove = new HashSet<SceneEntity>();

            _events = EntityEvents.None;

            ScriptingManager scripting = Engine.GlobalSingleton.ScriptingManager;
            scripting.AssemblyUnloading += OnAssemblyUnloading;
            scripting.NewAssemblyLoaded += OnNewAssemblyLoaded;

            scripting.TypeLoader.AddCallbackForTypeLoad<ComponentAttribute>(OnComponentTypeLoaded);
        }

        private void OnAssemblyUnloading(Assembly assembly)
        {
            _behaviourManager.DestroyBehavioursFrom(assembly);

            _registry.UnregisterComponentsFrom(assembly);
            _callbacks.RemoveListenersFrom(assembly);
            _behaviourManager.UnregisterBehavioursFrom(assembly);

            _dependencyGraph.BuildDependencyGraph();

            SceneManager sceneManager = Engine.GlobalSingleton.SceneManager;
            for (int i = 0; i < Arch.Core.ComponentRegistry.Types.Length; ++i)
            {
                Type? type = Arch.Core.ComponentRegistry.Types[i];
                if (type?.Assembly == assembly)
                {
                    Arch.Core.ComponentRegistry.Remove(type);
                }
            }

            sceneManager.World.TrimExcess();

            {
                Dictionary<QueryDescription, Query> queryCache = World_GetQueryCache(sceneManager.World);

                using RentedList<QueryDescription> keysToRemove = new RentedList<QueryDescription>();
                foreach (var (key, _) in queryCache)
                {
                    if (DoesSignatureHaveReferences(key.All, assembly) ||
                        DoesSignatureHaveReferences(key.Any, assembly) ||
                        DoesSignatureHaveReferences(key.None, assembly) ||
                        DoesSignatureHaveReferences(key.Exclusive, assembly))
                    {
                        keysToRemove.Add(key);
                    }

                    static bool DoesSignatureHaveReferences(Signature signature, Assembly assembly)
                    {
                        if (signature == Signature.Null)
                            return false;

                        foreach (var type in signature.Components)
                        {
                            if (type.Type.Assembly == assembly)
                            {
                                return true;
                            }
                        }

                        return false;
                    }
                }

                if (!keysToRemove.IsEmpty)
                {
                    foreach (QueryDescription key in keysToRemove)
                    {
                        queryCache.Remove(key);
                    }
                }
            }

            [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_QueryCache")]
            extern static Dictionary<QueryDescription, Query> World_GetQueryCache(World world);
        }

        private void OnNewAssemblyLoaded(Assembly assembly)
        {
            if (_hasModifiedRegistry)
            {
                _dependencyGraph.BuildDependencyGraph();
            }
        }

        private void OnComponentTypeLoaded(Type type, Attribute attribute, ReadOnlySpan<Attribute> allAttributes)
        {
            if (type.IsAssignableTo(typeof(IComponent)) && !type.IsAbstract && (type.IsValueType || type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, Type.EmptyTypes) != null))
            {
                _registry.RegisterComponent(type);
                _hasModifiedRegistry = true;
            }
        }

        internal void HandleRemovedEntities()
        {
            if (_entitiesToRemove.Count > 0)
            {
                foreach (SceneEntity entity in _entitiesToRemove)
                {
                    _behaviourManager.DestroyEntity(entity);
                    _componentReferences.DestroyEntity(entity);
                    EntityDestroyed?.Invoke(entity);
                    entity.Scene.World.Destroy(entity.WrappedEntity);
                }

                _entitiesToRemove.Clear();
            }
        }

        /// <inheritdoc cref="ComponentRegistry.RegisterComponentTemplated{T}"/>
        public void RegisterComponent<T>() where T : IComponent, new() => _registry.RegisterComponentTemplated<T>();

        /// <inheritdoc cref="ComponentDependencyGraph.BuildDependencyGraph"/>
        public void RebuildDependencyGraph()
        {
            _dependencyGraph.BuildDependencyGraph();
            _hasModifiedRegistry = false;
        }

        /// <inheritdoc cref="ComponentCallbacks.AddComponentAddedCallback{T}(ComponentCallback)"/>
        public void AddComponentAddedCallback<T>(ComponentCallback callback) where T : IComponent, new() => _callbacks.AddComponentAddedCallback<T>(callback);
        /// <inheritdoc cref="ComponentCallbacks.RemoveComponentAddedCallback{T}(ComponentCallback)"/>
        public void RemoveComponentAddedCallback<T>(ComponentCallback callback) where T : IComponent, new() => _callbacks.RemoveComponentAddedCallback<T>(callback);

        /// <inheritdoc cref="ComponentCallbacks.AddComponentAddedCallback{T}(ComponentCallback)"/>
        public void AddComponentRemovedCallback<T>(ComponentCallback callback) where T : IComponent, new() => _callbacks.AddComponentRemovedCallback<T>(callback);
        /// <inheritdoc cref="ComponentCallbacks.RemoveComponentAddedCallback{T}(ComponentCallback)"/>
        public void RemoveComponentRemovedCallback<T>(ComponentCallback callback) where T : IComponent, new() => _callbacks.RemoveComponentRemovedCallback<T>(callback);

        public Type? FindComponentFromFullName(string fullName) => _registry.FindComponentFromFullName(fullName);

        private ref GenericComponent AddComponentImpl(ref readonly Entity entity, Type type)
        {
            ref readonly ComponentRegistryEntry entry = ref _registry.FindComponentEntry(type);
            if (Unsafe.IsNullRef(in entry))
            {
                return ref Unsafe.NullRef<GenericComponent>();
            }

            ref readonly ComponentDependency dependency = ref _dependencyGraph.FindDependencyGraph(type);
            if (Unsafe.IsNullRef(in dependency))
            {
                EngLog.Scene.Error("Failed to find dependency graph for component: {c}", type);
                return ref Unsafe.NullRef<GenericComponent>();
            }

            ref GenericComponent comp = ref entry.TryGetRefImpl(in entity, out bool exists);
            if (!exists)
            {
                comp = ref entry.AddOrGetImpl(in entity);

                bool addedNewComponents = false;
                foreach (ComponentConnection connection in dependency.Connections)
                {
                    if (connection.Type == ConnectionType.DependsOn || connection.Type == ConnectionType.Connected)
                    {
                        if (connection.Component.IsClass)
                            AddComponentClassImpl(in entity, connection.Component);
                        else
                            AddComponentImpl(in entity, connection.Component);
                        addedNewComponents = true;
                    }
                }

                if (addedNewComponents)
                    comp = ref entry.TryGetRefImpl(in entity, out _);

                _callbacks.InvokeAdded(entity, type);

                if (Flags.HasFlag(_events, EntityEvents.EntityComponents))
                    ComponentAdded?.Invoke(entity, type);
            }

            return ref comp;
        }

        private IComponent? AddComponentClassImpl(ref readonly Entity entity, Type type)
        {
            ref readonly ComponentRegistryEntry entry = ref _registry.FindComponentEntry(type);
            if (Unsafe.IsNullRef(in entry))
            {
                return null;
            }

            ref readonly ComponentDependency dependency = ref _dependencyGraph.FindDependencyGraph(type);
            if (Unsafe.IsNullRef(in dependency))
            {
                EngLog.Scene.Error("Failed to find dependency graph for component: {c}", type);
                return null;
            }

            if (!entity.TryGet(entry.NativeType, out object? comp) || comp == null)
            {
                comp = entry.AddClassImpl(in entity);

                foreach (ComponentConnection connection in dependency.Connections)
                {
                    if (connection.Type == ConnectionType.DependsOn || connection.Type == ConnectionType.Connected)
                    {
                        if (connection.Component.IsClass)
                            AddComponentClassImpl(in entity, connection.Component);
                        else
                            AddComponentImpl(in entity, connection.Component);
                    }
                }

                if (comp is EntityBehaviour behaviour)
                    _behaviourManager.SetupBehaviour(entity, behaviour);
                _callbacks.InvokeAdded(entity, type);

                if (Flags.HasFlag(_events, EntityEvents.EntityComponents))
                    ComponentAdded?.Invoke(entity, type);
            }

            return (IComponent?)comp;
        }

        private bool RemoveComponentImpl(ref readonly Entity entity, Type type)
        {
            ref readonly ComponentRegistryEntry entry = ref _registry.FindComponentEntry(type);
            if (Unsafe.IsNullRef(in entry))
            {
                return false;
            }

            ref GenericComponent comp = ref entry.TryGetRefImpl(in entity, out bool exists);
            if (Unsafe.IsNullRef(in comp))
            {
                return false;
            }

            ref readonly ComponentDependency dependency = ref _dependencyGraph.FindDependencyGraph(type);
            if (Unsafe.IsNullRef(in dependency))
            {
                EngLog.Scene.Error("Failed to find dependency graph for component: {c}", type);
                return false;
            }

            foreach (ComponentConnection connection in dependency.Connections)
            {
                if (connection.Type == ConnectionType.DependentOf)
                {
                    ref readonly ComponentRegistryEntry dependentEntry = ref _registry.FindComponentEntry(type);
                    if (Unsafe.IsNullRef(in entry))
                        continue;

                    if (connection.Component.IsClass)
                    {
                        if (entity.Has(dependentEntry.NativeType))
                            return false;
                    }
                    else
                    {
                        dependentEntry.TryGetRefImpl(in entity, out exists);
                        if (exists)
                            return false;
                    }
                }
            }

            entry.RemoveImpl(in entity);
            _componentReferences.DestroyComponent(entity, Arch.Core.ComponentRegistry.TypeToComponentType[type]);

            // TODO: improve so if other components also have this connection dont remove it until they also are
            foreach (ComponentConnection connection in dependency.Connections)
            {
                if (connection.Type == ConnectionType.Connected)
                {
                    if (connection.Component.IsClass)
                    {
                        if (!RemoveComponentClassImpl(in entity, connection.Component))
                        {
                            throw new Exception();
                        }
                    }
                    else
                    {
                        if (!RemoveComponentImpl(in entity, connection.Component))
                        {
                            throw new Exception();
                        }
                    }
                }
            }

            _callbacks.InvokeRemoved(entity, type);

            if (Flags.HasFlag(_events, EntityEvents.EntityComponents))
                ComponentRemoved?.Invoke(entity, type);

            return true;
        }

        private bool RemoveComponentClassImpl(ref readonly Entity entity, Type type)
        {
            ref readonly ComponentRegistryEntry entry = ref _registry.FindComponentEntry(type);
            if (Unsafe.IsNullRef(in entry))
            {
                return false;
            }

            IComponent? comp = (IComponent?)entity.Get(entry.NativeType);
            if (comp == null)
            {
                return false;
            }

            ref readonly ComponentDependency dependency = ref _dependencyGraph.FindDependencyGraph(type);
            if (Unsafe.IsNullRef(in dependency))
            {
                EngLog.Scene.Error("Failed to find dependency graph for component: {c}", type);
                return false;
            }

            foreach (ComponentConnection connection in dependency.Connections)
            {
                if (connection.Type == ConnectionType.DependentOf)
                {
                    ref readonly ComponentRegistryEntry dependentEntry = ref _registry.FindComponentEntry(type);
                    if (Unsafe.IsNullRef(in entry))
                        continue;

                    if (connection.Component.IsClass)
                    {
                        if (entity.Has(dependentEntry.NativeType))
                            return false;
                    }
                    else
                    {
                        dependentEntry.TryGetRefImpl(in entity, out bool exists);
                        if (exists)
                            return false;
                    }
                }
            }

            entry.RemoveImpl(in entity);
            _componentReferences.DestroyComponent(entity, Arch.Core.ComponentRegistry.TypeToComponentType[type]);

            // TODO: improve so if other components also have this connection dont remove it until they also are
            foreach (ComponentConnection connection in dependency.Connections)
            {
                if (connection.Type == ConnectionType.Connected)
                {
                    if (connection.Component.IsClass)
                    {
                        if (!RemoveComponentClassImpl(in entity, connection.Component))
                        {
                            throw new Exception();
                        }
                    }
                    else
                    {
                        if (!RemoveComponentImpl(in entity, connection.Component))
                        {
                            throw new Exception();
                        }
                    }
                }
            }

            if (comp is EntityBehaviour behaviour)
                _behaviourManager.DestroyBehaviour(entity, behaviour);
            _callbacks.InvokeRemoved(entity, type);

            if (Flags.HasFlag(_events, EntityEvents.EntityComponents))
                ComponentRemoved?.Invoke(entity, type);

            return true;
        }

        internal ref T AddComponent<T>(ref readonly Entity entity) where T : IComponent
        {
            return ref Unsafe.As<GenericComponent, T>(ref AddComponentImpl(in entity, typeof(T)));
        }

        internal bool RemoveComponent<T>(ref readonly Entity entity) where T : IComponent
        {
            return RemoveComponentImpl(in entity, typeof(T));
        }

        internal ref T SetComponent<T>(ref readonly Entity entity, T value)
        {
            ref T comp = ref entity.TryGetRef<T>(out bool exists);
            if (!exists)
                comp = ref Unsafe.As<GenericComponent, T>(ref AddComponentImpl(in entity, typeof(T)));

            comp = value;
            return ref comp;
        }

        internal IComponent? AddComponent(ref readonly Entity entity, Type type)
        {
            ref readonly ComponentRegistryEntry entry = ref _registry.FindComponentEntry(type);
            if (Unsafe.IsNullRef(in entry))
            {
                return null;
            }

            if (type.IsClass)
                return AddComponentClassImpl(in entity, type);
            else
                return entry.BoxImpl(ref AddComponentImpl(in entity, type));
        }

        internal bool RemoveComponent(ref readonly Entity entity, Type type)
        {
            if (type.IsClass)
                return RemoveComponentClassImpl(in entity, type);
            else
                return RemoveComponentImpl(in entity, type);
        }

        internal IComponent SetComponent(ref readonly Entity entity, Type type, IComponent value)
        {
            if (!entity.Has(type))
                AddComponentImpl(in entity, type);
            entity.Set((object)value);

            return value;
        }

        internal void ChangeEntityParent(Entity entity, Entity newParent)
        {
            if (_relationshipManager.SetParent(entity, newParent))
            {
                if (Flags.HasFlag(_events, EntityEvents.EntityRelationship))
                    EntityParentChange?.Invoke(entity);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void SetEntityName(Entity entity, string newName)
        {
            entity.Get<EntityName>().Name = newName;

            if (Flags.HasFlag(_events, EntityEvents.EntityData))
                EntityRenamed?.Invoke(entity);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void SetEntityEnabled(Entity entity, bool isEnabled)
        {
            entity.Get<EntityEnabled>().Enabled = isEnabled;

            if (Flags.HasFlag(_events, EntityEvents.EntityData))
                EntityEnabled?.Invoke(entity);
        }

        internal Entity CreateReadyEntity(Scene scene, bool suppressCreationEvent = false)
        {
            Entity e = scene.World.Create(
                new EntityScene { SceneId = scene.Id },
                new EntityEnabled { Enabled = true },
                new EntityName { Name = "New SceneEntity" },
                new EntityRelationships { });

            AddComponent<Transform>(in e);

            if (!suppressCreationEvent)
                EntityCreated?.Invoke(e);
            return e;
        }

        internal void CreateReadyEntities(Scene scene, Span<SceneEntity> outputEntities, bool suppressCreationEvent = false)
        {
            if (outputEntities.IsEmpty)
            {
                return;
            }
        
            using RentedArray<Entity> tempEntities = new RentedArray<Entity>(outputEntities.Length);
        
            Signature signature = new Signature(
                typeof(EntityScene),
                typeof(EntityEnabled),
                typeof(EntityName),
                typeof(EntityRelationships),
                typeof(Transform),
                typeof(LocalTransform),
                typeof(WorldTransform));
        
            scene.World.Create(
                tempEntities.Span,
                signature,
                outputEntities.Length);

            Slot from = scene.World.GetEntityData(tempEntities[^1]).Slot;
            Slot to = scene.World.GetEntityData(tempEntities[0]).Slot;

            Archetype archetype = tempEntities[0].GetArchetype();
            for (int chunkIndex = from.ChunkIndex; chunkIndex >= to.ChunkIndex; --chunkIndex)
            {
                ref Chunk chunk = ref archetype.GetChunk(chunkIndex);

                bool isStart = chunkIndex == from.ChunkIndex;
                bool isEnd = chunkIndex == to.ChunkIndex;

                int upper = isStart ? from.Index + 1 : chunk.Count;
                int lower = isEnd ? to.Index : 0;

                chunk.GetSpan<EntityScene>()[lower..upper].Fill(new EntityScene { SceneId = scene.Id });
                chunk.GetSpan<EntityEnabled>()[lower..upper].Fill(new EntityEnabled { Enabled = true });
                chunk.GetSpan<EntityName>()[lower..upper].Fill(new EntityName { Name = "New SceneEntity" });

                chunk.GetSpan<Transform>()[lower..upper].Fill(new Transform { });
                chunk.GetSpan<LocalTransform>()[lower..upper].Clear();
                chunk.GetSpan<WorldTransform>()[lower..upper].Fill(new WorldTransform { });

                // Contains objects so it needs to be created unique per entity
                foreach (ref EntityRelationships comp in chunk.GetSpan<EntityRelationships>()[lower..upper])
                {
                    comp = new EntityRelationships { };
                }
            }
        
            for (int i = 0; i < outputEntities.Length; i++)
            {
                ref SceneEntity e = ref outputEntities[i];
                e = tempEntities[i];
        
                if (!suppressCreationEvent)
                    EntityCreated?.Invoke(e);
            }
        }

        internal void CreateReadyEntities(Scene scene, ReadOnlySpan<ComponentType> signature, Span<SceneEntity> outputEntities, bool suppressCreationEvent = false)
        {
            if (outputEntities.IsEmpty)
            {
                return;
            }
        
            using RentedArray<Entity> tempEntities = new RentedArray<Entity>(outputEntities.Length);
        
            using RentedList<ComponentType> realSignature = [
                typeof(EntityScene),
                typeof(EntityEnabled),
                typeof(EntityName),
                typeof(EntityRelationships),
                typeof(Transform)
                ];
        
            foreach (ComponentType type in signature)
            {
                if (!realSignature.Contains(type))
                {
                    realSignature.Add(type);
                }
            }
        
            for (int i = 4; i < realSignature.Count; ++i)
            {
                ComponentType type = realSignature[i];
                Type realType = type.Type;
        
                ref readonly ComponentDependency dependency = ref _dependencyGraph.FindDependencyGraph(realType);
                if (Unsafe.IsNullRef(in dependency))
                {
                    EngLog.Scene.Error("Failed to find dependency graph for component: {c}", type);
                    throw new InvalidOperationException($"Failed to find dependency graph for component: {type}");
                }
        
                foreach (ComponentConnection connection in dependency.ConnectionsList)
                {
                    if (connection.Type == ConnectionType.Connected || connection.Type == ConnectionType.DependsOn)
                    {
                        ComponentType aliasType = connection.Component;
                        if (!realSignature.Contains(aliasType))
                        {
                            realSignature.Add(aliasType);
                        }
                    }
                }
            }

            scene.World.Create(
                tempEntities.Span,
                realSignature.AsSpan(),
                outputEntities.Length);

            Slot from = scene.World.GetEntityData(tempEntities[^1]).Slot;
            Slot to = scene.World.GetEntityData(tempEntities[0]).Slot;

            Archetype archetype = tempEntities[0].GetArchetype();
            for (int chunkIndex = from.ChunkIndex; chunkIndex >= to.ChunkIndex; --chunkIndex)
            {
                ref Chunk chunk = ref archetype.GetChunk(chunkIndex);

                bool isStart = chunkIndex == from.ChunkIndex;
                bool isEnd = chunkIndex == to.ChunkIndex;

                int upper = isStart ? from.Index + 1 : chunk.Count;
                int lower = isEnd ? to.Index : 0;

                chunk.GetSpan<EntityScene>()[lower..upper].Fill(new EntityScene { SceneId = scene.Id });
                chunk.GetSpan<EntityEnabled>()[lower..upper].Fill(new EntityEnabled { Enabled = true });
                chunk.GetSpan<EntityName>()[lower..upper].Fill(new EntityName { Name = "New SceneEntity" });

                chunk.GetSpan<Transform>()[lower..upper].Fill(new Transform { });
                chunk.GetSpan<LocalTransform>()[lower..upper].Clear();
                chunk.GetSpan<WorldTransform>()[lower..upper].Fill(new WorldTransform { });

                // Contains objects so it needs to be created unique per entity
                foreach (ref EntityRelationships comp in chunk.GetSpan<EntityRelationships>()[lower..upper])
                {
                    comp = new EntityRelationships { };
                }
            }

            for (int i = 0; i < outputEntities.Length; i++)
            {
                ref SceneEntity e = ref outputEntities[i];
                e = tempEntities[i];
        
                if (!suppressCreationEvent)
                    EntityCreated?.Invoke(e);
            }
        }

        internal void DestroyEntity(Entity entity, bool dontRemoveFromParent = false)
        {
            _entitiesToRemove.Add(entity);

            if (!dontRemoveFromParent)
                ChangeEntityParent(entity, Entity.Null);

            ref EntityRelationships relationships = ref entity.TryGetRef<EntityRelationships>(out _);
            Debug.Assert(!Unsafe.IsNullRef(in relationships));

            if (relationships.Children.Count > 0)
            {
                foreach (Entity child in relationships.Children)
                {
                    DestroyEntity(entity, true);
                }
            }
        }

        public ComponentRegistry Registry => _registry;
        public ComponentDependencyGraph DependencyGraph => _dependencyGraph;
        internal BehaviourManager BehaviourManager => _behaviourManager;

        internal ComponentReferences ComponentReferences => _componentReferences;

        public static EntityEvents Events { get => Instance._events; set => Instance._events = value; }

        public static event Action<SceneEntity>? EntityRenamed;
        public static event Action<SceneEntity>? EntityEnabled;

        public static event Action<SceneEntity>? EntityParentChange;

        public static event Action<SceneEntity, Type>? ComponentAdded;
        public static event Action<SceneEntity, Type>? ComponentRemoved;

        public static event Action<SceneEntity>? EntityCreated;
        public static event Action<SceneEntity>? EntityDestroyed;

        public static SceneEntityManager Instance => Unsafe.As<SceneEntityManager>(s_instance.Target!);
    }

    public enum EntityEvents : byte
    {
        None = 0,

        /// <summary>
        /// <see cref="SceneEntityManager.EntityRenamed"/>
        /// <see cref="SceneEntityManager.EntityEnabled"/>
        /// </summary>
        EntityData = 0,

        /// <summary>
        /// <see cref="SceneEntityManager.EntityParentChange"/>
        /// </summary>
        EntityRelationship,

        /// <summary>
        /// <see cref="SceneEntityManager.ComponentAdded"/>
        /// <see cref="SceneEntityManager.ComponentRemoved"/>
        /// </summary>
        EntityComponents
    }
}
