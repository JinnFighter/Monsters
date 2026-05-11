using System;
using System.Collections.Generic;

namespace Logic.NodeLogic.Nodes.Conditions
{
    public class ConditionAndNode : ConditionNode
    {
        [Input(dynamicPortList = true)] public bool Conditions;

        public string ConditionsPortName => nameof(Conditions);

        public override Type GetLogicType()
        {
            return typeof(ConditionAndNodeLogic);
        }
    }

    public class ConditionAndNodeLogic : ConditionNodeLogic<ConditionAndNode>
    {
        private readonly List<ConditionNodeLogicBase> _conditionNodes = new();

        protected override void FillParamsInner(ConditionAndNode node)
        {
            foreach (var conditionNode in node.GetInputValues<ConditionNode>(node.ConditionsPortName))
                _conditionNodes.Add((ConditionNodeLogicBase)NodeLogicPool.GetLogic(conditionNode));
        }

        protected override void ResetParamsInner()
        {
            foreach (var conditionNode in _conditionNodes) NodeLogicPool.Release(conditionNode);
            _conditionNodes.Clear();
        }

        public override bool IsTriggered()
        {
            foreach (var conditionNode in _conditionNodes)
                if (!conditionNode.IsTriggered())
                    return false;

            return true;
        }
    }
}