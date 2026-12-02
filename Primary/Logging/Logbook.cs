using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Primary.Collections;
using Primary.Collections.ReadOnly;

namespace Primary.Logging
{
    public sealed class Logbook
    {
        private readonly int _maxMemoryUsage;

        private CircularBuffer<LogMessage> _log;
        private int _logMemoryUsage;

        private Lock _lock;

        public Logbook()
        {
            s_isLogbookEnabled = AppArguments.GetValueOrDefault("no-logbook", true);

            _maxMemoryUsage = AppArguments.GetValueOrDefault("logbook-max-size", DefaultLogbookCapacity);

            _log = new CircularBuffer<LogMessage>(32);
            _logMemoryUsage = 0;

            _lock = new Lock();
        }

        private void AppendLogToBuffer(string logMessage, Exception? logException)
        {
            int logSize = Math.Min(logMessage.Length * Unsafe.SizeOf<char>(), 16);

            using (_lock.EnterScope())
            {
                int popCount = 0;
                if (_logMemoryUsage + logSize > _maxMemoryUsage)
                {
                    if (_log.IsEmpty)
                        return;

                    do
                    {
                        LogMessage message = _log.PopFront();
                        _logMemoryUsage -= message.ByteSize;

                        ++popCount;
                    } while (_logMemoryUsage + logSize > _maxMemoryUsage);
                }

                if (_log.Count >= _log.Capacity)
                {
                    _log.EnsureCapacity(_log.Capacity * 2);
                }

                _log.PushBack(new LogMessage(logMessage, logException, logSize));
                _logMemoryUsage += logSize;

                OnLogMessage?.Invoke(logMessage, logException, popCount);
            }
        }

        public Lock.Scope GetLogMessagesScope() => _lock.EnterScope();

        public ROCircularBuffer<LogMessage> Messages => _log;

        public int MaxMemoryUsage => _maxMemoryUsage;
        public int CurrentMemoryUsage => _logMemoryUsage;

        public event Action<string, Exception?, int>? OnLogMessage;

        internal static void LogNewMessage(string logMessage, Exception? logException)
        {
            if (s_isLogbookEnabled)
                Engine.GlobalSingleton.Logbook.AppendLogToBuffer(logMessage, logException);
        }

        private static bool s_isLogbookEnabled;

        public static bool IsLogbookEnabled => s_isLogbookEnabled;

        public const int DefaultLogbookCapacity = 32768;
    }

    public readonly record struct LogMessage(string Message, Exception? Exception, int ByteSize);
}
