using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Primary.Console.Providers
{
    internal sealed class BooleanTypeProvider : CVarTypeProvider
    {
        protected internal override void DeserializeInto(ReadOnlySpan<char> source, FieldInfo field, object? target)
        {
            field.SetValue(target, bool.Parse(source));
        }

        protected internal override object? ExecuteWith(ReadOnlySpan<char> source, MethodInfo method, object? target)
        {
            return method.Invoke(target, [bool.Parse(source)]);
        }
    }
}
