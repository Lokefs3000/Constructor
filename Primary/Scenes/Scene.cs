using Arch.Core;
using Arch.Core.Extensions;
using Primary.Common;
using Primary.Components;
using Primary.Editor;

namespace Primary.Scenes
{
    public sealed class Scene : IDisposable
    {
        private readonly int _id;
        private readonly Guid _guid;
        private string _name;

        private readonly World _world;
        private readonly Components.SceneEntityManager _entityManager;

        private readonly SceneEntity _root;

        private bool _disposedValue;

        internal Scene(int id, Guid guid, string name, World world, Components.SceneEntityManager entityManager)
        {
            _id = id;
            _guid = guid;
            _name = name;

            _world = world;
            _entityManager = entityManager;

            _root = _entityManager.CreateReadyEntity(this, true);
            _root.WrappedEntity.Add(new SceneTagComponent(_id));

            _root.AddComponent<Transform>();
        }

        public SceneEntity CreateEntity(SceneEntity parent)
        {
            if (!parent.IsNull && parent.Scene != this)
            {
                throw new InvalidOperationException("Entity parent must belong to the same scene it is created within");
            }

            SceneEntity newEntity = _entityManager.CreateReadyEntity(this);
            newEntity.Parent = parent.IsNull ? _root : parent;

            return newEntity;
        }

        public void CreateEntities(SceneEntity parent, Span<SceneEntity> outputEntities)
        {
            if (outputEntities.IsEmpty)
            {
                return;
            }
        
            if (!parent.IsNull && parent.Scene != this)
            {
                throw new InvalidOperationException("Entity parent must belong to the same scene it is created within");
            }
        
            _entityManager.CreateReadyEntities(this, outputEntities);
        
            parent = parent.IsNull ? _root : parent;
            foreach (SceneEntity entity in outputEntities)
            {
                entity.Parent = parent;
            }
        }

        public void CreateEntities(SceneEntity parent, ReadOnlySpan<Type> signature, Span<SceneEntity> outputEntities)
        {
            if (outputEntities.IsEmpty)
            {
                return;
            }
        
            if (!parent.IsNull && parent.Scene != this)
            {
                throw new InvalidOperationException("Entity parent must belong to the same scene it is created within");
            }
        
            using RentedArray<ComponentType> signatureReal = new RentedArray<ComponentType>(signature.Length);
            for (int i = 0; i < signature.Length; ++i)
            {
                signatureReal[i] = signature[i];
            }
        
            _entityManager.CreateReadyEntities(this, signatureReal.Span, outputEntities);
        
            parent = parent.IsNull ? _root : parent;
            foreach (SceneEntity entity in outputEntities)
            {
                entity.Parent = parent;
            }
        }
        
        public void CreateEntities(SceneEntity parent, ReadOnlySpan<ComponentType> signature, Span<SceneEntity> outputEntities)
        {
            if (outputEntities.IsEmpty)
            {
                return;
            }
        
            if (!parent.IsNull && parent.Scene != this)
            {
                throw new InvalidOperationException("Entity parent must belong to the same scene it is created within");
            }
        
            _entityManager.CreateReadyEntities(this, signature, outputEntities);
        
            parent = parent.IsNull ? _root : parent;
            foreach (SceneEntity entity in outputEntities)
            {
                entity.Parent = parent;
            }
        }

        private void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    _root.Destroy();
                }

                _disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        [InspectorHidden]
        internal readonly record struct SceneTagComponent(int SceneId) : IComponent;

        public int Id => _id;
        public Guid Guid => _guid;
        public SceneEntity Root => _root;

        public World World => _world;

        public string Name { get => _name; set => _name = value; }
    }
}
