using Primary.Editor;
using System.Numerics;
using System.Runtime.Serialization;

namespace Primary.Components
{
    [Component]
    [ComponentConnections(typeof(LocalTransform), typeof(WorldTransform))]
    public record struct Transform : IComponent
    {
        private Vector3 _position = Vector3.Zero;
        private Quaternion _rotation = Quaternion.Identity;
        private Vector3 _scale = Vector3.One;

        [IgnoreDataMember] private TransformInvalidFlags _invalidFlags;

        public Transform()
        {
            _position = Vector3.Zero;
            _rotation = Quaternion.Identity;
            _scale = Vector3.One;

            _invalidFlags = TransformInvalidFlags.Invalid | TransformInvalidFlags.Self;
        }

        public Transform(Vector3 position, Quaternion rotation, Vector3 scale)
        {
            _position = position;
            _rotation = rotation;
            _scale = scale;

            _invalidFlags = TransformInvalidFlags.Invalid | TransformInvalidFlags.Self;
        }

        public Vector3 Position { readonly get => _position; set { _position = value; _invalidFlags |= TransformInvalidFlags.Invalid | TransformInvalidFlags.Self; } }
        public Quaternion Rotation { readonly get => _rotation; set { _rotation = value; _invalidFlags |= TransformInvalidFlags.Invalid | TransformInvalidFlags.Self; } }
        public Vector3 Scale { readonly get => _scale; set { _scale = value; _invalidFlags |= TransformInvalidFlags.Invalid | TransformInvalidFlags.Self; } }

        [IgnoreDataMember]
        internal TransformInvalidFlags InvalidFlags { readonly get => _invalidFlags; set => _invalidFlags = value; }
    }

    [Component]
    [ComponentUsage(CanBeAdded: false), DontSerializeComponent]
    [InspectorHidden]
    public record struct LocalTransform : IComponent
    {
        public Matrix4x4 Transformation;
        public long UpdateIndex;

        public readonly Vector3 Position => Transformation.Translation;

        public readonly Vector3 ForwardVector => new Vector3(Transformation.M31, Transformation.M32, Transformation.M33);
        public readonly Vector3 UpVector => new Vector3(Transformation.M21, Transformation.M22, Transformation.M23);
        public readonly Vector3 RightVector => new Vector3(Transformation.M11, Transformation.M12, Transformation.M13);
    }

    [Component]
    [ComponentUsage(CanBeAdded: false), DontSerializeComponent]
    [InspectorHidden]
    public struct WorldTransform : IComponent
    {
        public Matrix4x4 Transformation;
        public long UpdateIndex = -1;

        public WorldTransform()
        {
        }

        public readonly Vector3 Position => Transformation.Translation;

        public readonly Vector3 ForwardVector => Transformation.Z.AsVector3();
        public readonly Vector3 UpVector => Transformation.Y.AsVector3();
        public readonly Vector3 RightVector => Transformation.X.AsVector3();

        public readonly bool HasHadAnyUpdates => UpdateIndex > -1;
    }

    [Flags]
    public enum TransformInvalidFlags : byte
    {
        None = 0,

        Invalid = 1 << 0,
        Self = 1 << 1,
        AllChildren = 1 << 2
    }
}
