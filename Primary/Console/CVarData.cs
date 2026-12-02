using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Primary.Console
{
    public sealed class CVarData : CVarBase
    {
        private readonly string _fullName;
        private readonly string _namespace;
        private readonly string? _description;

        private readonly FieldInfo _field;
        private readonly object? _target;
        private readonly CVarTypeProvider _typeProvider;

        internal CVarData(string fullName, string @namespace, string? description, FieldInfo field, object? target, CVarTypeProvider typeProvider)
        {
            _fullName = fullName;
            _namespace = @namespace;
            _description = description;

            _field = field;
            _target = target;
            _typeProvider = typeProvider;
        }

        protected internal override void Parse(ReadOnlySpan<char> source)
        {
            _typeProvider.DeserializeInto(source, _field, _target);
        }

        protected internal override void Execute()
        {
            if (_description == null)
            {
                EngLog.Console.Information("{cvar} currently has the value: {val}", _fullName, _field.GetValue(_target));
            }
            else
            {
                EngLog.Console.Information(s_withDescTemplate, _fullName, _field.GetValue(_target), _description);
            }
        }

        public override string FullName => _fullName;
        public override string Namespace => _namespace;
        public override string? Description => _description;

        public FieldInfo Field => _field;
        public object? Target => _target;
        public CVarTypeProvider TypeProvider => _typeProvider;

        private static readonly string s_withDescTemplate = $"{{cvar}} currently has the value: {{val}}{Environment.NewLine}    {{desc}}";
    }
}
