using System;
using XNode;

namespace Logic.NodeLogic.Nodes.Conditions
{
    public class ConditionFinishNode : NodeBase
    {
        [Input(ShowBackingValue.Never, ConnectionType.Override)]
        public ConditionNode Input;

        public override object GetValue(NodePort port)
        {
            return this;
        }
        
        public override Type GetLogicType()
        {
            return typeof(ConditionFinishNodeLogic);
        }
    }
    
    public class ConditionFinishNodeLogic : ConditionNodeLogicBase
    {
        private ConditionNodeLogicBase _conditionNode;

        public override bool IsTriggered()
        {
            return _conditionNode.IsTriggered();
        }

        public override void FillParams(NodeBase node)
        {
            _conditionNode = (ConditionNodeLogicBase)NodeLogicPool.GetLogic(node);
        }

        public override void ResetParams()
        {
            NodeLogicPool.Release(_conditionNode);
            _conditionNode = null;
        }
    }

}