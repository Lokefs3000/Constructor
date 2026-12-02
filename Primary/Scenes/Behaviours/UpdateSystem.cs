using System;
using System.Collections.Generic;
using System.Text;
using Arch.Core;
using Primary.Profiling;

namespace Primary.Scenes.Behaviours
{
    internal abstract class UpdateSystem
    {
        protected readonly ProfilerMarker _marker;
        protected readonly HashSet<ComponentType> _transformUpdateTypes;

        protected UpdateSystem(string name)
        {
            _marker = ProfilingManager.CreateMarker(name);
            _transformUpdateTypes = new HashSet<ComponentType>();
        }

        protected internal void AddComponentType(ComponentType type) => _transformUpdateTypes.Add(type);
        protected internal void RemoveComponentType(ComponentType type) => _transformUpdateTypes.Remove(type);

        protected internal abstract void Execute();

        protected virtual bool IsActive => true;
    }
}
