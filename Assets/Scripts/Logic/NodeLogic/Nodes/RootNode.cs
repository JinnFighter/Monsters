using System;

namespace Logic.NodeLogic.Nodes
{
    public class RootNode : NodeBase
    {
        [Output(ShowBackingValue.Never, ConnectionType.Override)]
        public NodeBase Output;

        public override Type GetLogicType()
        {
            return typeof(RootNodeLogic);
        }
    }

    public class RootNodeLogic : NodeLogicBase
    {
        public override void FillParams(NodeBase node)
        {
        }

        public override void ResetParams()
        {
        }
    }
}