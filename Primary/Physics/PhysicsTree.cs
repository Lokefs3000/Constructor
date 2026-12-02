using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Primary.Collections;
using Primary.Components;
using Primary.Scenes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Primary.Physics
{
    public sealed class PhysicsTree
    {
        private readonly Dictionary<SceneEntity, PhysicsTreeNode> _tree;

        internal PhysicsTree()
        {
            _tree = new Dictionary<SceneEntity, PhysicsTreeNode>();
        }

        internal void AddCollider(SceneEntity entity, Collider collider)
        {
            ref PhysicsTreeNode dictValue = ref CollectionsMarshal.GetValueRefOrAddDefault(_tree, entity, out bool exists);
            if (exists)
            {
                if (collider != dictValue.Object)
                    throw new InvalidOperationException($"Entity '{entity}' already has a different physics object assigned '{dictValue.Object}'");

                EngLog.Physics.Warning("Entity '{e}' already has this physics object assigned", entity);
                return;
            }

            dictValue = new PhysicsTreeNode(entity, collider);
        }

        internal void RemoveCollider(SceneEntity entity)
        {
            _tree.Remove(entity);
        }

        internal void AddRigidObject(SceneEntity entity, RigidObject rigidObject)
        {
            ref PhysicsTreeNode dictValue = ref CollectionsMarshal.GetValueRefOrAddDefault(_tree, entity, out bool exists);
            if (exists)
            {
                if (rigidObject != dictValue.Object)
                    throw new InvalidOperationException($"Entity '{entity}' already has a different physics object assigned '{dictValue}'");

                EngLog.Physics.Warning("Entity '{e}' already has this physics object assigned", entity);
                return;
            }

            dictValue = new PhysicsTreeNode(entity, rigidObject);
        }

        internal ref PhysicsTreeNode FindParentNode(SceneEntity entity)
        {
            do
            {
                ref PhysicsTreeNode treeNode = ref CollectionsMarshal.GetValueRefOrNullRef(_tree, entity);
                if (!Unsafe.IsNullRef(in treeNode))
                {
                    return ref treeNode;
                }
            } while (!(entity = entity.Parent).IsNull);

            return ref Unsafe.NullRef<PhysicsTreeNode>();
        }

        internal ref PhysicsTreeNode TryGetNode(SceneEntity entity)
        {
            return ref CollectionsMarshal.GetValueRefOrNullRef(_tree, entity);
        }
    }

    public record struct PhysicsTreeNode
    {
        public readonly SceneEntity Entity;
        public readonly IPhysicsObject Object;
        public SceneEntity Parent;
        public RentedSwapAndPopList<SceneEntity> Children;

        public PhysicsTreeNode(SceneEntity entity, IPhysicsObject physicsObject)
        {
            Entity = entity;
            Object = physicsObject;
            Parent = SceneEntity.Null;
            Children = new RentedSwapAndPopList<SceneEntity>();
        }
    }
}
