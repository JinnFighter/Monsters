using System;
using Common;
using VContainer;
using XNode;

namespace Logic.NodeLogic.Nodes
{
    public abstract class NodeBase : Node
    {
        public abstract Type GetLogicType();
    }

    public abstract class NodeLogicBase
    {
        protected readonly string LogCategory = "Nodes";
        protected INodeLogicPool NodeLogicPool;
        public bool IsInitialized { get; private set; }

        public void Initialize(IObjectResolver resolver, INodeLogicPool nodeLogicPool)
        {
            if (IsInitialized) return;

            CustomLogger.Instance.Log(LogCategory, "NodeHandler {0} is initializing", GetType().Name);

            NodeLogicPool = nodeLogicPool;
            IsInitialized = true;
            InitInner(resolver);
        }

        public void Terminate()
        {
            if (!IsInitialized) return;

            CustomLogger.Instance.Log(LogCategory, "NodeHandler {0} is terminating", GetType().Name);
            IsInitialized = false;

            TerminateInner();
        }

        public abstract void FillParams(NodeBase node);

        public abstract void ResetParams();

        protected virtual void InitInner(IObjectResolver resolver)
        {
        }

        protected virtual void TerminateInner()
        {
        }
    }
    
    public abstract class NodeLogic : NodeLogicBase
    {
    }
}