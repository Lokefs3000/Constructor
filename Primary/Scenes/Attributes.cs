using System;
using System.Collections.Generic;
using System.Text;

namespace Primary.Scenes
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class ComponentSerializerAttribute : Attribute
    {
        private readonly Type _type;

        public ComponentSerializerAttribute(Type type)
        {
            _type = type;
        }

        public Type Type => _type;
    }
}
