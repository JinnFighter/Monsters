namespace Logic.NodeLogic.Nodes.Values
{
    public abstract class ValueNodeLogic<T, V> : ValueNodeLogicBase<V> where T : ValueNode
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