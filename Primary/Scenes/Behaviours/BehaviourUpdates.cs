using System;
using System.Collections.Generic;
using System.Text;
using Arch.Core;
using Primary.Profiling;

namespace Primary.Scenes.Behaviours
{
    internal sealed class BehaviourUpdates
    {
        private readonly ProfilerMarker _marker;
        private readonly TransformUpdateSystem _transformUpdate;

        internal BehaviourUpdates()
        {
            _marker = ProfilingManager.CreateMarker("UpdBehaviours");
            _transformUpdate = new TransformUpdateSystem();
        }

        internal void Execute()
        {
            using (new ProfilingScope(_marker))
            {
                _transformUpdate.Execute();
            }
        }

        internal TransformUpdateSystem TransformUpdate => _transformUpdate;
    }

    internal readonly record struct ArchetypeChunkKey(Archetype Archetype, int ChunkIndex) : IEquatable<ArchetypeChunkKey>
    {
        public override int GetHashCode() => HashCode.Combine(Archetype, ChunkIndex);
    }
}
