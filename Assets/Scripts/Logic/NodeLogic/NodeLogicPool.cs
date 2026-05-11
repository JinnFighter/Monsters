using System;
using System.Collections.Generic;
using Logic.NodeLogic.Nodes;
using VContainer;

namespace Logic.NodeLogic
{
    public class NodeLogicPool : INodeLogicPool
    {
        private readonly Dictionary<Type, Stack<NodeLogicBase>> _logicPool = new();

        [Inject] private IObjectResolver _objectResolver;

        public void Initialize()
        {
        }

        public void Terminate()
        {
            foreach (var logicStack in _logicPool.Values)
                while (logicStack.Count > 0)
                    logicStack.Pop().Terminate();

            _logicPool.Clear();
        }

        public NodeLogicBase GetLogic(NodeBase nodeBase)
        {
            var logicType = nodeBase.GetLogicType();
            if (!_logicPool.TryGetValue(logicType, out var logicStack))
            {
                logicStack = new Stack<NodeLogicBase>();
                _logicPool.Add(logicType, logicStack);
            }

            NodeLogicBase logic;
            if (logicStack.Count == 0)
                logic = Activator.CreateInstance(logicType) as NodeLogicBase;
            else
                logic = (Nodes.NodeLogic)logicStack.Pop();

            logic.Initialize(_objectResolver, this);
            logic.FillParams(nodeBase);
            return logic;
        }

        public void Release<T>(T logic) where T : NodeLogicBase
        {
            logic.ResetParams();
            _logicPool[logic.GetType()].Push(logic);
        }
    }
}