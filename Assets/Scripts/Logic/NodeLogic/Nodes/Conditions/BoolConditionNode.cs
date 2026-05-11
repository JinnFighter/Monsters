using System;
using UnityEngine;

namespace Logic.NodeLogic.Nodes.Conditions
{
    public class BoolConditionNode : ConditionNode
    {
        [SerializeField] private bool _value;
        public bool Value => _value;


        public override Type GetLogicType()
        {
            return typeof(BoolConditionNodeLogic);
        }
    }

    public class BoolConditionNodeLogic : ConditionNodeLogic<BoolConditionNode>
    {
        private bool _value;

        protected override void FillParamsInner(BoolConditionNode node)
        {
            _value = node.Value;
        }

        public override bool IsTriggered()
        {
            return _value;
        }
    }
}