using Common;

namespace Logic.NodeLogic.Nodes.States
{
    public abstract class StateNode : StateNodeBase
    {
        [Input(ShowBackingValue.Never)] public NodeBase Input;

        [Output(ShowBackingValue.Never, ConnectionType.Override)]
        public NodeBase Output;

        public string InputName => nameof(Input);
        public string OutputName => nameof(Output);
    }

    public abstract class StateNodeLogic<T> : StateNodeLogicBase where T : StateNodeBase
    {
        protected T node;

        public sealed override void FillParams(NodeBase nodeBase)
        {
            node = (T)nodeBase;
            FillParamsInner((T)nodeBase);
        }

        public sealed override void ResetParams()
        {
            ResetParamsInner();
        }

        protected virtual void FillParamsInner(T stateNode)
        {
        }

        protected virtual void ResetParamsInner()
        {
        }

        public sealed override void EnterState(StateNodeBase nodeBase)
        {
            CustomLogger.Instance.Log(LogCategory, "Entering State Handler {0}", GetType().Name);
            EnterStateInner();
        }

        public sealed override void ExitState()
        {
            CustomLogger.Instance.Log(LogCategory, "Exiting State Handler {0}", GetType().Name);
            ExitStateInner();
        }

        protected virtual void EnterStateInner()
        {
        }

        protected virtual void ExitStateInner()
        {
        }
    }
}