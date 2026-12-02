using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Primary.Console
{
    public abstract class CVarBase
    {
        protected internal abstract void Parse(ReadOnlySpan<char> source);
        protected internal abstract void Execute();

        public abstract string FullName { get; }
        public abstract string Namespace { get; }
        public abstract string? Description { get; }
    }
}
