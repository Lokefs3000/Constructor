using Arch.Core;
using Primary.Common;
using Primary.Components;
using Primary.Profiling;
using Primary.Scenes;
using Primary.Scenes.Behaviours;
using Primary.Scenes.Components;
using Schedulers;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Primary.Systems
{
    public struct FlagTransformsSystem : ISystem, IDisposable, IForEachWithEntity<Transform>
    {
        public FlagTransformsSystem()
        {
            SceneEntityManager.Events |= EntityEvents.EntityRelationship;
            SceneEntityManager.EntityParentChange += OnEntityParentChanged;
        }

        public readonly void Dispose()
        {
            SceneEntityManager.EntityParentChange -= OnEntityParentChanged;
        }

        private static void OnEntityParentChanged(SceneEntity entity)
        {
            ref Transform transform = ref entity.GetComponent<Transform>();
            if (!Unsafe.IsNullRef(in transform))
            {
                transform.InvalidFlags |= TransformInvalidFlags.Invalid | TransformInvalidFlags.Self | TransformInvalidFlags.AllChildren;
            }
        }

        public void Schedule(World world, JobScheduler scheduler)
        {
            using (new ProfilingScope("Flag transforms"))
            {
                TransformUpdateSystem transformUpdate = SceneEntityManager.Instance.BehaviourManager.Updates.TransformUpdate;

                Query query = world.Query(in s_query);
                foreach (ref Chunk chunk in query)
                {
                    ref Entity firstEntity = ref chunk.Entity(0);
                    ref Transform firstTransform = ref chunk.GetFirst<Transform>();

                    bool hasTransformUpdated = false;

                    foreach (int entityIndex in chunk)
                    {
                        ref Entity entity = ref Unsafe.Add(ref firstEntity, entityIndex);
                        ref Transform transform = ref Unsafe.Add(ref firstTransform, entityIndex);

                        if (Flags.HasFlag(transform.InvalidFlags, TransformInvalidFlags.Invalid))
                        {
                            SceneEntity sceneEntity = entity;
                            while ((sceneEntity = sceneEntity.Parent) != SceneEntity.Null)
                            {
                                ref Transform subTransform = ref sceneEntity.GetComponent<Transform>();
                                if (!Unsafe.IsNullRef(in subTransform))
                                {
                                    if (Flags.HasFlag(subTransform.InvalidFlags, TransformInvalidFlags.Invalid))
                                        break;

                                    subTransform.InvalidFlags |= TransformInvalidFlags.Invalid;
                                }
                            }

                            hasTransformUpdated = true;
                        }
                    }

                    if (hasTransformUpdated)
                    {
                        transformUpdate.
                    }
                }

                world.InlineEntityQuery<FlagTransformsSystem, Transform>(s_query, ref this);
            }
        }

        private static readonly QueryDescription s_query = new QueryDescription().WithAll<Transform>();

        public ref readonly QueryDescription Description => ref s_query;
        public bool SystemNeedsFullExecutionTime => false;
    }
}
