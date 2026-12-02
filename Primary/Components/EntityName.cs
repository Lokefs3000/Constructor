using Primary.Editor;

namespace Primary.Components
{
    [Component, DontSerializeComponent]
    [InspectorHidden]
    public record struct EntityName : IComponent
    {
        public string Name;
    }
}
