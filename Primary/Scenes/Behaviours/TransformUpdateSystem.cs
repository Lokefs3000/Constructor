using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Arch.Core;
using CommunityToolkit.HighPerformance;
using Primary.Collections;
using Primary.Components;
using Primary.Components.Behaviour;
using Primary.Profiling;
using Primary.Timing;

namespace Primary.Scenes.Behaviours
{
    internal sealed class TransformUpdateSystem : UpdateSystem
    {
        private readonly HashSet<ArchetypeChunkKey> _activeChunks;

        internal TransformUpdateSystem() : base("TransformUpdate")
        {
            _activeChunks = new HashSet<ArchetypeChunkKey>();
        }

        internal void AddActiveChunk(ref Chunk chunk)
        {
            _activeChunks.Add(new ArchetypeChunkKey(chunk.))
        }

        protected internal override void Execute()
        {
            if (_activeChunks.Count == 0)
                return;

            using (new ProfilingScope(_marker))
            {
                long frameIndex = Time.FrameIndex;
                foreach (ArchetypeChunkKey key in _activeChunks)
                {
                    Archetype archetype = key.Archetype;
                    ref Chunk chunk = ref key.Archetype.GetChunk(key.ChunkIndex);
                    ref WorldTransform firstTransform = ref chunk.GetFirst<WorldTransform>();

                    foreach (ComponentType componentType in archetype.Signature.Components)
                    {
                        if (_transformUpdateTypes.Contains(componentType))
                        {
                            Array array = chunk.GetArray(componentType);
                            ref ITransformUpdateListener firstListener = ref Unsafe.As<ITransformUpdateListener[]>(array).DangerousGetReference();

                            for (int i = 0; i < chunk.Count; ++i)
                            {
                                ref WorldTransform transform = ref Unsafe.Add(ref firstTransform, i);
                                if (transform.UpdateIndex >= frameIndex)
                                {
                                    ref ITransformUpdateListener listener = ref Unsafe.Add(ref firstListener, i);

                                    try
                                    {
                                        listener.OnTransformUpdate();
                                    }
                                    catch (Exception ex)
                                    {
                                        EngLog.Scene.Error(ex, "Failed to update behaviour");
                                    }
                                }
                            }
                        }
                    }
                }

                _activeChunks.Clear();
            }
        }

        protected override bool IsActive => _activeChunks.Count > 0;
    }
}
