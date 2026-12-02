using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace Primary.Console
{
    public abstract class CVarTypeProvider
    {
        protected internal abstract void DeserializeInto(ReadOnlySpan<char> source, FieldInfo field, object? target);
        protected internal abstract object? ExecuteWith(ReadOnlySpan<char> source, MethodInfo method, object? target);
    }
}
