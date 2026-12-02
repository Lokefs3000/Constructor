using Primary.Editor;

namespace Primary.Components
{
    [Component, DontSerializeComponent]
    [InspectorHidden]
    public record struct EntityScene : IComponent
    {
        public int SceneId;

        public EntityScene()
        {
        }
    }
}
