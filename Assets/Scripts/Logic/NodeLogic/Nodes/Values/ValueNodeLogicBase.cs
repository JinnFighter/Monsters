namespace Logic.NodeLogic.Nodes.Values
{
    public abstract class ValueNodeLogicBase<V> : NodeLogic
    {
        public abstract V GetValue();
    }
}