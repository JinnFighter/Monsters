using System;
using System.Collections.Generic;
using Logic.NodeLogic.Nodes.Actions;

namespace Logic.NodeLogic.Nodes.States
{
    public class ActionsStateNode : StateNode
    {
        [Input(ShowBackingValue.Never, dynamicPortList = true)]
        public ActionNode Actions;

        public string ActionPortName => nameof(Actions);

        public override Type GetLogicType()
        {
            return typeof(ActionsStateNodeLogic);
        }
    }

    public class ActionsStateNodeLogic : StateNodeLogic<ActionsStateNode>
    {
        private readonly List<ActionNodeLogicBase> _actions = new();

        protected override void FillParamsInner(ActionsStateNode stateNode)
        {
            foreach (var port in stateNode.DynamicInputs)
            {
                var value = port.GetInputValue<ActionNode>();
                _actions.Add((ActionNodeLogicBase)NodeLogicPool.GetLogic(value));
            }
        }

        protected override void ResetParamsInner()
        {
            foreach (var actionArrayNodeLogic in _actions) NodeLogicPool.Release(actionArrayNodeLogic);
            _actions.Clear();
        }

        protected override void EnterStateInner()
        {
            foreach (var actionArrayNodeLogic in _actions) actionArrayNodeLogic.DoAction();
            node.GotoState(node.OutputName);
        }
    }
}