using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Hexa.NET.ImGui;
using Hexa.NET.ImGui.Backends.SDL3;
using NativeCollections;
using Primary.Polling;
using Primary.Windowing;
using PrimaryEditor.Project;
using SDL;

namespace VoxelizationDemo.Editor
{
    internal sealed class ContextManager : IDisposable, IEventHandler
    {
        private NativeArray<byte> _iniFilePath;

        private readonly ImGuiContextPtr _context;
        private bool _isSDL3Setup;

        private bool _disposedValue;

        internal ContextManager()
        {
            string iniFilePath = Path.Combine(ProjectData.Instance!.Paths.RootFolder, "imgui.ini");
            _iniFilePath = new NativeArray<byte>(Encoding.UTF8.GetMaxByteCount(iniFilePath.Length) + 1);
            int byteCount = Encoding.UTF8.GetBytes(iniFilePath, _iniFilePath.AsSpan());
            _iniFilePath[byteCount] = (byte)'\0';

            _context = ImGui.CreateContext();
            _isSDL3Setup = false;

            ApplyStyle();

            _context.IO.ConfigFlags |= ImGuiConfigFlags.DockingEnable;

            unsafe
            {
                _context.IO.IniFilename = _iniFilePath.Buffer;
            }
        }

        private void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    if (_isSDL3Setup)
                        ImGuiImplSDL3.Shutdown();
                    ImGui.DestroyContext();

                    _iniFilePath.Dispose();
                    _iniFilePath = NativeArray<byte>.Empty;
                }

                _disposedValue = true;
            }
        }

        ~ContextManager()
        {
            Dispose(disposing: false);
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        // based on 'https://github.com/ocornut/imgui/issues/707#issuecomment-4107169777'
        private void ApplyStyle()
        {
            ref ImGuiStyle style = ref _context.Style;
            Span<Vector4> colors = style.Colors;

            unsafe
            {
                // Until my bindings update this hacky fix will work
                _context.IO.Fonts->AddFontFromFileTTF("./ProggyForever-Regular.ttf"u8);
            }

            style.FontSizeBase = 14.0f;

            style.WindowPadding = new Vector2(10.0f, 10.0f);
            style.FramePadding = new Vector2(6.0f, 4.0f);
            style.ItemSpacing = new Vector2(6.0f, 5.0f);
            style.ItemInnerSpacing = new Vector2(4.0f, 5.0f);
            style.IndentSpacing = 12.0f;
            style.ScrollbarSize = 14.0f;
            style.GrabMinSize = 12.0f;

            style.WindowRounding = 2.0f;
            style.ChildRounding = 2.0f;
            style.FrameRounding = 2.0f;
            style.PopupRounding = 4.0f;
            style.ScrollbarRounding = 8.0f;
            style.GrabRounding = 1.0f;
            style.TabRounding = 5.0f;

            style.WindowBorderSize = 1.0f;
            style.FrameBorderSize = 0.0f;
            style.PopupBorderSize = 1.0f;

            style.TreeLinesFlags = ImGuiTreeNodeFlags.DrawLinesFull;
            style.TreeLinesSize = 1.0f;

            style.SeparatorTextAlign = new Vector2(0.1f, 0.5f);

            colors[(int)ImGuiCol.Text] = new Vector4(0.95f, 0.96f, 0.98f, 1.00f);
            colors[(int)ImGuiCol.TextDisabled] = new Vector4(0.36f, 0.42f, 0.47f, 1.00f);
            colors[(int)ImGuiCol.WindowBg] = new Vector4(0.11f, 0.15f, 0.17f, 1.00f);
            colors[(int)ImGuiCol.ChildBg] = new Vector4(0.15f, 0.18f, 0.22f, 1.00f);
            colors[(int)ImGuiCol.PopupBg] = new Vector4(0.08f, 0.08f, 0.08f, 0.94f);
            colors[(int)ImGuiCol.Border] = new Vector4(0.26f, 0.29f, 0.34f, 1.00f);
            colors[(int)ImGuiCol.BorderShadow] = new Vector4(0.00f, 0.00f, 0.00f, 0.00f);
            colors[(int)ImGuiCol.FrameBg] = new Vector4(0.20f, 0.25f, 0.29f, 1.00f);
            colors[(int)ImGuiCol.FrameBgHovered] = new Vector4(0.12f, 0.20f, 0.28f, 1.00f);
            colors[(int)ImGuiCol.FrameBgActive] = new Vector4(0.09f, 0.12f, 0.14f, 1.00f);
            colors[(int)ImGuiCol.TitleBg] = new Vector4(0.09f, 0.12f, 0.14f, 0.65f);
            colors[(int)ImGuiCol.TitleBgActive] = new Vector4(0.08f, 0.10f, 0.12f, 1.00f);
            colors[(int)ImGuiCol.TitleBgCollapsed] = new Vector4(0.00f, 0.00f, 0.00f, 0.51f);
            colors[(int)ImGuiCol.MenuBarBg] = new Vector4(0.15f, 0.18f, 0.22f, 1.00f);
            colors[(int)ImGuiCol.ScrollbarBg] = new Vector4(0.02f, 0.02f, 0.02f, 0.39f);
            colors[(int)ImGuiCol.ScrollbarGrab] = new Vector4(0.20f, 0.25f, 0.29f, 1.00f);
            colors[(int)ImGuiCol.ScrollbarGrabHovered] = new Vector4(0.18f, 0.22f, 0.25f, 1.00f);
            colors[(int)ImGuiCol.ScrollbarGrabActive] = new Vector4(0.09f, 0.21f, 0.31f, 1.00f);
            colors[(int)ImGuiCol.CheckMark] = new Vector4(0.28f, 0.56f, 1.00f, 1.00f);
            colors[(int)ImGuiCol.SliderGrab] = new Vector4(0.28f, 0.56f, 1.00f, 1.00f);
            colors[(int)ImGuiCol.SliderGrabActive] = new Vector4(0.37f, 0.61f, 1.00f, 1.00f);
            colors[(int)ImGuiCol.Button] = new Vector4(0.20f, 0.25f, 0.29f, 1.00f);
            colors[(int)ImGuiCol.ButtonHovered] = new Vector4(0.28f, 0.56f, 1.00f, 1.00f);
            colors[(int)ImGuiCol.ButtonActive] = new Vector4(0.06f, 0.53f, 0.98f, 1.00f);
            colors[(int)ImGuiCol.Header] = new Vector4(0.20f, 0.25f, 0.29f, 0.55f);
            colors[(int)ImGuiCol.HeaderHovered] = new Vector4(0.26f, 0.59f, 0.98f, 0.80f);
            colors[(int)ImGuiCol.HeaderActive] = new Vector4(0.26f, 0.59f, 0.98f, 1.00f);
            colors[(int)ImGuiCol.Separator] = new Vector4(0.20f, 0.25f, 0.29f, 1.00f);
            colors[(int)ImGuiCol.SeparatorHovered] = new Vector4(0.10f, 0.40f, 0.75f, 0.78f);
            colors[(int)ImGuiCol.SeparatorActive] = new Vector4(0.10f, 0.40f, 0.75f, 1.00f);
            colors[(int)ImGuiCol.ResizeGrip] = new Vector4(0.26f, 0.59f, 0.98f, 0.25f);
            colors[(int)ImGuiCol.ResizeGripHovered] = new Vector4(0.26f, 0.59f, 0.98f, 0.67f);
            colors[(int)ImGuiCol.ResizeGripActive] = new Vector4(0.26f, 0.59f, 0.98f, 0.95f);
            colors[(int)ImGuiCol.Tab] = new Vector4(0.11f, 0.15f, 0.17f, 1.00f);
            colors[(int)ImGuiCol.TabHovered] = new Vector4(0.26f, 0.59f, 0.98f, 0.80f);
            colors[(int)ImGuiCol.TabSelected] = new Vector4(0.20f, 0.25f, 0.29f, 1.00f);
            colors[(int)ImGuiCol.TabDimmed] = new Vector4(0.11f, 0.15f, 0.17f, 1.00f);
            colors[(int)ImGuiCol.TabDimmedSelected] = new Vector4(0.11f, 0.15f, 0.17f, 1.00f);
            colors[(int)ImGuiCol.PlotLines] = new Vector4(0.61f, 0.61f, 0.61f, 1.00f);
            colors[(int)ImGuiCol.PlotLinesHovered] = new Vector4(1.00f, 0.43f, 0.35f, 1.00f);
            colors[(int)ImGuiCol.PlotHistogram] = new Vector4(0.90f, 0.70f, 0.00f, 1.00f);
            colors[(int)ImGuiCol.PlotHistogramHovered] = new Vector4(1.00f, 0.60f, 0.00f, 1.00f);
            colors[(int)ImGuiCol.TextSelectedBg] = new Vector4(0.26f, 0.59f, 0.98f, 0.35f);
            colors[(int)ImGuiCol.DragDropTarget] = new Vector4(1.00f, 1.00f, 0.00f, 0.90f);
            colors[(int)ImGuiCol.NavCursor] = new Vector4(0.26f, 0.59f, 0.98f, 1.00f);
            colors[(int)ImGuiCol.NavWindowingHighlight] = new Vector4(1.00f, 1.00f, 1.00f, 0.70f);
            colors[(int)ImGuiCol.NavWindowingDimBg] = new Vector4(0.80f, 0.80f, 0.80f, 0.20f);
            colors[(int)ImGuiCol.ModalWindowDimBg] = new Vector4(0.80f, 0.80f, 0.80f, 0.35f);
        }

        public void Handle(ref readonly SDL_Event @event)
        {
            if (_isSDL3Setup)
            {
                SDL_Event eventCopy = @event;
                ImGuiImplSDL3.ProcessEvent(ref Unsafe.As<SDL_Event, SDLEvent>(ref eventCopy));
            }
        }

        internal void StartFrame()
        {
            if (!_isSDL3Setup)
            {
                unsafe
                {
                    ImGuiImplSDL3.SetCurrentContext(_context);
                    ImGuiImplSDL3.InitForOther(new SDLWindowPtr((SDLWindow*)WindowManager.Instance.PrimaryWindow!.InternalWindowInterop));
                }

                _isSDL3Setup = true;
            }

            ImGuiImplSDL3.NewFrame();
            ImGui.NewFrame();

            // ImGui.DockSpaceOverViewport(ImGuiDockNodeFlags.PassthruCentralNode);
        }

        internal void EndFrame()
        {
            ImGui.Render();
        }

        internal ImGuiContextPtr ImGuiCtx => _context;
    }
}
