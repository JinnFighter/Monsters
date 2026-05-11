using XNode;

namespace Logic.NodeLogic.Nodes.Actions
{
    public abstract class ActionNode : NodeBase
    {
        [Output(ShowBackingValue.Never, ConnectionType.Override)]
        public ActionNode Output;

        public override object GetValue(NodePort port)
        {
            return this;
        }
    }

    public abstract class ActionNodeLogicBase : NodeLogic
    {
        public abstract void DoAction();
    }

    public abstract class ActionNodeLogic<T> : ActionNodeLogicBase where T : ActionNode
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