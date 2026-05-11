using XNode;

namespace Logic.NodeLogic.Nodes.Conditions
{
    public abstract class ConditionNode : NodeBase
    {
        [Output(ShowBackingValue.Never, ConnectionType.Override)]
        public ConditionNode Output;

        public override object GetValue(NodePort port)
        {
            return this;
        }
    }

    public abstract class ConditionNodeLogicBase : NodeLogic
    {
        public abstract bool IsTriggered();
    }

    public abstract class ConditionNodeLogic<T> : ConditionNodeLogicBase where T : ConditionNode
    {
        public override void FillParams(NodeBase node)
        {
            FillParamsInner((T)node);
        }

        public override void ResetParams()
        {
            ResetParamsInner();
        }

        protected virtual void FillParamsInner(T node)
        {
        }

        protected virtual void ResetParamsInner()
        {
        }
    }
}