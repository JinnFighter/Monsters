using System;
using Logic.NodeLogic.Nodes.Conditions;

namespace Logic.NodeLogic.Nodes.States
{
    public class ConditionStateNode : StateNodeBase
    {
        [Input(ShowBackingValue.Never)] public ConditionNode Condition;

        [Input(ShowBackingValue.Never)] public NodeBase Input;

        [Output(ShowBackingValue.Never, ConnectionType.Override)]
        public NodeBase IsTrue;

        [Output(ShowBackingValue.Never, ConnectionType.Override)]
        public NodeBase IsFalse;

        public string InputName => nameof(Input);
        public string ConditionName => nameof(Condition);
        public string IsTrueName => nameof(IsTrue);
        public string IsFalseName => nameof(IsFalse);

        public override Type GetLogicType()
        {
            return typeof(ConditionStateNodeLogic);
        }
    }

    public class ConditionStateNodeLogic : StateNodeLogic<ConditionStateNode>
    {
        private ConditionNodeLogicBase _condition;

        protected override void FillParamsInner(ConditionStateNode stateNode)
        {
            var value = stateNode.GetInputValue<ConditionNode>(stateNode.ConditionName);
            _condition = (ConditionNodeLogicBase)NodeLogicPool.GetLogic(value);
        }

        protected override void ResetParamsInner()
        {
            NodeLogicPool.Release(_condition);
            _condition = null;
        }

        protected override void EnterStateInner()
        {
            node.GotoState(_condition.IsTriggered() ? node.IsTrueName : node.IsFalseName);
        }
    }
}