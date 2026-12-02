using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using Primary.Timing;

namespace Primary.Profiling
{
    public sealed class ProfilerMarker
    {
        private readonly Assembly _originAssembly;
        private readonly string _name;

        private long _timerStartFrameIndex;
        private long _timerEndFrameIndex;

        private long _startTime;
        private long _endTime;

        internal ProfilerMarker(Assembly originAssembly, string name)
        {
            _originAssembly = originAssembly;
            _name = name;

            _timerStartFrameIndex = -1;
            _timerEndFrameIndex = -1;
            
            _startTime = -1;
            _endTime = -1;
        }

        public void Destroy()
        {
            ProfilingManager.Instance.DestroyMarker(this);
        }

        internal void StartWithTime(long startTime)
        {
            _timerStartFrameIndex = Time.FrameIndex + 1;
            _startTime = startTime;

            _timerEndFrameIndex = -1;
            _endTime = -1;
        }

        internal void StopWithTime(long endTime)
        {
            _timerEndFrameIndex = Time.FrameIndex + 1;
            _endTime = endTime;
        }

        internal void Start() => StartWithTime(ProfilingManager.Instance.TimestampFromStart);
        internal void Stop() => StopWithTime(ProfilingManager.Instance.TimestampFromStart);

        internal Assembly SourceAssembly => _originAssembly;
        public string Name => _name;

        public bool IsOutdated => Math.Max(_timerStartFrameIndex, _timerEndFrameIndex) < Time.FrameIndex;
        public bool IsActive => _endTime == -1;

        public long StartTime => _startTime;
        public long EndTime => _endTime;
        public long Duration => _endTime - _startTime;
    }
}
