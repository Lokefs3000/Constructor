using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Interop.PhysX
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct PxNodeIndex
    {
        [FieldOffset(0)]
        public PxNodeIndex_IDs mIDs;
        [FieldOffset(0)]
        public ulong mInd;
    }
}
