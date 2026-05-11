using System;

namespace Logic.NodeLogic.Nodes
{
    public class FinishNode : NodeBase
    {
        [Input(ShowBackingValue.Never)] public NodeBase Input;

        public override Type GetLogicType()
        {
            return typeof(FinishNodeLogic);
        }
    }

    public class FinishNodeLogic : NodeLogicBase
    {
        public override void FillParams(NodeBase node)
        {
        }

        public override void ResetParams()
        {
        }
    }
}