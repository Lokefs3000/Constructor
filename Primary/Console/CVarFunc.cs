using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Primary.Console
{
    public sealed class CVarFunc : CVarBase
    {
        private readonly string _fullName;
        private readonly string _namespace;
        private readonly string? _description;

        private readonly MethodInfo _method;
        private readonly object? _target;
        private readonly CVarTypeProvider? _typeProvider;

        internal CVarFunc(string fullName, string @namespace, string? description, MethodInfo method, object? target, CVarTypeProvider? typeProvider)
        {
            _fullName = fullName;
            _namespace = @namespace;
            _description = description;

            _method = method;
            _target = target;
            _typeProvider = typeProvider;
        }

        protected internal override void Parse(ReadOnlySpan<char> source)
        {
            if (_typeProvider == null)
            {
                throw new InvalidOperationException("No arguments supported");
            }

            object?  ret = _typeProvider.ExecuteWith(source, _method, _target);

            if (ret != null)
            {
                EngLog.Console.Information("{cvar}: {res}", _fullName, ret);
            }
        }

        protected internal override void Execute()
        {
            if (_typeProvider != null)
            {
                throw new InvalidOperationException("Must have argument/s supplied");
            }

            object? ret = _method.Invoke(_target, null);

            if (ret != null)
            {
                EngLog.Console.Information("{cvar}: {res}", _fullName, ret);
            }
        }

        public override string FullName => _fullName;
        public override string Namespace => _namespace;
        public override string? Description => _description;

        public MethodInfo Method => _method;
        public object? Target => _target;
        public CVarTypeProvider? TypeProvider => _typeProvider;
    }
}
