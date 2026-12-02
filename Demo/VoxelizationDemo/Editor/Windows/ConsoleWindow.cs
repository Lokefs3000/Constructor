using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Hexa.NET.ImGui;
using Primary.Collections;
using Primary.Common;
using Primary.Console;
using Primary.Logging;
using VoxelizationDemo.Core;

namespace VoxelizationDemo.Editor.Windows
{
    internal sealed class ConsoleWindow : IEditorWindow, IDisposable
    {
        private readonly Logbook _logbook;
        private readonly CircularBuffer<ConsoleLineData> _consoleLines;

        private int _newLinesSinceLast;
        private float _totalConsoleLineHeight;

        private int _shouldScrollNextFrame;

        public ConsoleWindow()
        {
            _logbook = VoxelRuntime.Instance.Logbook;
            _consoleLines = new CircularBuffer<ConsoleLineData>(64);

            _newLinesSinceLast = 0;
            _totalConsoleLineHeight = 0.0f;

            _shouldScrollNextFrame = 0;

            using (_logbook.GetLogMessagesScope())
            {
                _logbook.OnLogMessage += OnLogMessage;

                _consoleLines.EnsureCapacity(_logbook.Messages.Count);
                foreach (LogMessage message in _logbook.Messages)
                {
                    OnLogMessage(message.Message, message.Exception, 0);
                }
            }
        }

        void IDisposable.Dispose()
        {
            _logbook.OnLogMessage -= OnLogMessage;
        }

        private void OnLogMessage(string logMessage, Exception? exception, int popCount)
        {
            if (popCount > 0)
            {
                do
                {
                    _consoleLines.PopFront();
                } while (--popCount > 0);
            }

            if (_consoleLines.IsFull)
            {
                _consoleLines.EnsureCapacity(_consoleLines.Count * 2);
            }

            _consoleLines.PushBack(new ConsoleLineData(-1.0f, logMessage));
            ++_newLinesSinceLast;
        }

        public bool UpdateAndRender()
        {
            bool isOpen = true;
            if (ImGui.Begin("Console"u8, ref isOpen, ImGuiWindowFlags.MenuBar))
            {
                if (ImGui.BeginMenuBar())
                {
                    ImGui.Text($"{_consoleLines.Count} lines - {FileUtility.FormatSize(_logbook.CurrentMemoryUsage, "F2")} ({_logbook.CurrentMemoryUsage / (double)_logbook.MaxMemoryUsage:f1})");
                    ImGui.EndMenuBar();
                }

                ImGuiContextPtr context = ImGui.GetCurrentContext();
                ref ImGuiWindowPtr currentWindow = ref context.CurrentWindow;

                Vector2 totalContentAvail = ImGui.GetContentRegionAvail();
                if (ImGui.BeginChild("LOG"u8, new Vector2(totalContentAvail.X, totalContentAvail.Y - ImGui.GetFrameHeight() - context.Style.ItemSpacing.Y)))
                {
                    float contentOffset = ImGui.GetScrollY();
                    bool isFullyScrolled = contentOffset >= ImGui.GetScrollMaxY() - 1e-5f;

                    if (_shouldScrollNextFrame > 0)
                    {
                        ImGui.SetScrollY(ImGui.GetScrollMaxY());

                        if (isFullyScrolled)
                            --_shouldScrollNextFrame;
                        else
                            _shouldScrollNextFrame = 2;
                    }

                    Vector2 contentAvail = ImGui.GetContentRegionAvail();

                    {
                        Vector2 prevScreenCursor = currentWindow.DC.CursorPos;
                        ImGui.Dummy(new Vector2(1.0f, _totalConsoleLineHeight));
                        currentWindow.DC.CursorPos = prevScreenCursor;
                    }

                    float wrapWidth = contentAvail.X;

                    if (_newLinesSinceLast > 0)
                    {
                        for (int i = _newLinesSinceLast; i >= 0; --i)
                        {
                            int index = i;

                            ref ConsoleLineData lineData = ref _consoleLines[_consoleLines.Count - index];
                            _totalConsoleLineHeight -= lineData.LineHeight;

                            lineData.LineHeight = ImGui.CalcTextSize(lineData.Message, false, wrapWidth).Y;
                            _totalConsoleLineHeight += lineData.LineHeight;
                        }

                        if (isFullyScrolled)
                        {
                            Vector2 prevScreenCursor = currentWindow.DC.CursorPos;
                            ImGui.Dummy(new Vector2(1.0f, _totalConsoleLineHeight));
                            currentWindow.DC.CursorPos = prevScreenCursor;

                            _shouldScrollNextFrame = 2;
                        }

                        _newLinesSinceLast = 0;
                    }

                    float screenMinPosition = currentWindow.DC.CursorPos.Y;

                    float minPosition = contentOffset;
                    float maxPosition = contentOffset + contentAvail.Y;

                    ImGui.PushTextWrapPos(wrapWidth);

                    if (false && contentOffset / ImGui.GetScrollMaxY() > 0.5f)
                    {
                        float currentPosition = contentAvail.Y + ImGui.GetScrollMaxY();
                        for (int i = _consoleLines.Count - 1; i >= 0; --i)
                        {
                            ref ConsoleLineData lineData = ref _consoleLines[i];
                            float nextPosition = currentPosition - lineData.LineHeight - context.Style.ItemSpacing.Y;

                            if (nextPosition <= maxPosition)
                            {
                                if (currentPosition + lineData.LineHeight < minPosition)
                                    break;

                                currentWindow.DC.CursorPos.Y = currentPosition - lineData.LineHeight + screenMinPosition;
                                ImGui.Text(lineData.Message);
                            }

                            currentPosition = nextPosition;
                        }
                    }
                    else
                    {
                        float currentPosition = 0.0f;
                        for (int i = 0; i < _consoleLines.Count; ++i)
                        {
                            ref ConsoleLineData lineData = ref _consoleLines[i];
                            float nextPosition = currentPosition + lineData.LineHeight + context.Style.ItemSpacing.Y;

                            if (nextPosition >= minPosition)
                            {
                                if (currentPosition - lineData.LineHeight > maxPosition)
                                    break;

                                currentWindow.DC.CursorPos.Y = currentPosition + screenMinPosition;
                                ImGui.Text(lineData.Message);
                            }

                            currentPosition = nextPosition;
                        }
                    }

                    ImGui.PopTextWrapPos();

                    ImGui.EndChild();
                }

                string command = string.Empty;

                ImGui.PushItemWidth(totalContentAvail.X);
                ImGui.InputTextWithHint("##CMDLINE"u8, "Command line input"u8, ref command, 1024);

                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    ConsoleManager.Send(command);
                }
            }
            ImGui.End();

            return isOpen;
        }

        private record struct ConsoleLineData(float LineHeight, string Message);
    }
}
