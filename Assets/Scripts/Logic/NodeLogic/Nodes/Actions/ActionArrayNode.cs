using System;
using System.Collections.Generic;

namespace Logic.NodeLogic.Nodes.Actions
{
    public class ActionArrayNode : ActionNode
    {
        [Input(ShowBackingValue.Never, dynamicPortList = true)]
        public ActionNode Actions;

        public string ActionPortName => nameof(Actions);

        public override Type GetLogicType()
        {
            return typeof(ActionArrayNodeLogicBase);
        }
    }

    public class ActionArrayNodeLogicBase : ActionNodeLogic<ActionArrayNode>
    {
        private readonly List<ActionNodeLogicBase> _actions = new();

        protected override void FillParamsInner(ActionArrayNode node)
        {
            foreach (var actionNode in node.GetInputValues<ActionNode>(node.ActionPortName))
                _actions.Add((ActionNodeLogicBase)NodeLogicPool.GetLogic(actionNode));
        }

        protected override void ResetParamsInner()
        {
            foreach (var actionArrayNodeLogic in _actions) NodeLogicPool.Release(actionArrayNodeLogic);
            _actions.Clear();
        }

        public override void DoAction()
        {
            foreach (var actionArrayNodeLogic in _actions) actionArrayNodeLogic.DoAction();
        }
    }
}