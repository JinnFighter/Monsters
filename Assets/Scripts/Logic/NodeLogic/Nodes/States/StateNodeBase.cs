using Logic.NodeLogic.Graph;

namespace Logic.NodeLogic.Nodes.States
{
    public abstract class StateNodeBase : NodeBase
    {
        protected StateMachineGraph Owner => (StateMachineGraph)graph;
        
        public void GotoState(string portName, int connectionId = 0)
        {
            var port = GetOutputPort(portName);
            var connection = port.GetConnection(connectionId);
            Owner.SwitchState((NodeBase)connection.node);
        }
    }

    public abstract class StateNodeLogicBase : NodeLogic
    {
        public abstract void EnterState(StateNodeBase nodeBase);

        public abstract void ExitState();
    }
}