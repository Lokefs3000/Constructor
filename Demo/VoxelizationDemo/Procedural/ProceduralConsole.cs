using System;
using System.Collections.Generic;
using System.Text;
using Primary.Console;
using VoxelizationDemo.Core;

namespace VoxelizationDemo.Procedural
{
    [ConsoleName("gen")]
    internal sealed class ProceduralConsole
    {
        [ConsoleName("scene1")]
        public static void GenerateScene1()
        {
            TestScene1.Generate(VoxelRuntime.Instance);
        }
    }
}
