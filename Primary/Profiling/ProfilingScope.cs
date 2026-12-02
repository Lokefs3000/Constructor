using CommunityToolkit.HighPerformance;
using System.Runtime.CompilerServices;

namespace Primary.Profiling
{
    public readonly record struct ProfilingScope : IDisposable
    {
        private readonly int? _hash;
        private readonly ProfilerMarker? _marker;

        public ProfilingScope(ProfilerMarker marker) : this(marker.Name, marker)
        {
        }

        public ProfilingScope(string name, ProfilerMarker? marker = null)
        {
            _hash = name.GetDjb2HashCode();
            _marker = marker;

            long startTime = ProfilingManager.BeginProfiling(name, _hash.GetValueOrDefault());
            marker?.StartWithTime(startTime);
        }

        public void Dispose()
        {
            if (_hash.HasValue)
            {
                long endTime = ProfilingManager.EndProfiling(_hash.GetValueOrDefault());
                _marker?.StopWithTime(endTime);
            }
            else
            {
                _marker?.Stop();
            }
        }
    }
}
