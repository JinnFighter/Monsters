using Logic.NodeLogic.Nodes;
using Logic.NodeLogic.Nodes.States;
using UnityEngine;
using UnityEngine.Events;
using VContainer;
using XNode;

namespace Logic.NodeLogic.Graph
{
    public abstract class StateMachineGraph : NodeGraph
    {
        [SerializeField] private RootNode _rootNode;
        [SerializeField] private FinishNode _finalNode;
        private INodeLogicPool _logicPool;
        public UnityEvent<StateNodeBase> OnStateEntered { get; } = new();
        public UnityEvent<StateNodeBase> OnStateExited { get; } = new();
        public UnityEvent OnStarted { get; } = new();
        public UnityEvent OnFinished { get; } = new();
        public StateNodeBase CurrentNode { get; private set; }
        public StateNodeLogicBase CurrentNodeLogic { get; private set; }

        public void Initialize(IObjectResolver resolver)
        {
            _logicPool = resolver.Resolve<INodeLogicPool>();
        }

        public void Terminate()
        {
            CurrentNode = null;
            if (CurrentNodeLogic != null)
            {
                CurrentNodeLogic.ExitState();
                CurrentNodeLogic.Terminate();
                _logicPool.Release(CurrentNodeLogic);
                CurrentNodeLogic = null;
            }
        }

        public void StartGraph()
        {
            CurrentNode = null;
            SwitchState((StateNodeBase)_rootNode.GetOutputPort("Output").GetConnection(0).node);
            OnStarted.Invoke();
        }

        public void StopGraph()
        {
            if (CurrentNodeLogic != null)
            {
                CurrentNodeLogic.ExitState();
                _logicPool.Release(CurrentNodeLogic);
                CurrentNodeLogic = null;
            }
        }

        public void SwitchState(NodeBase eventNode)
        {
            if (CurrentNode != null)
            {
                CurrentNodeLogic.ExitState();
                OnStateExited.Invoke(CurrentNode);
            }

            if (eventNode == _finalNode)
            {
                CurrentNode = null;
                _logicPool.Release(CurrentNodeLogic);
                CurrentNodeLogic = null;
                OnFinished.Invoke();
                return;
            }

            CurrentNode = (StateNodeBase)eventNode;

            if (CurrentNode == null) return;

            CurrentNodeLogic = (StateNodeLogicBase)_logicPool.GetLogic(CurrentNode);
            CurrentNodeLogic.EnterState(CurrentNode);
            OnStateEntered.Invoke(CurrentNode);
        }
    }
}