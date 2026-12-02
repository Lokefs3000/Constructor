using System;
using System.Collections.Generic;
using System.Text;
using Hexa.NET.ImGui;

namespace VoxelizationDemo.Editor.Windows
{
    internal sealed class DearImGuiStyleWindow : IEditorWindow
    {
        public bool UpdateAndRender()
        {
            bool isOpen = true;
            if (ImGui.Begin("DearImGui style editor"u8, ref isOpen))
            {
                ImGui.ShowStyleEditor();
            }
            ImGui.End();

            return isOpen;
        }
    }
}
