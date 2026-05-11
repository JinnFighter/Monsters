using XNode;

namespace Logic.NodeLogic.Nodes.Values
{
    public abstract class ValueNode : NodeBase
    {
        [Output(ShowBackingValue.Never, ConnectionType.Override)]
        public ValueNode Output;

        public override object GetValue(NodePort port)
        {
            return this;
        }
    }
}