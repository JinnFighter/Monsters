using Logic.NodeLogic.Nodes;

namespace Logic.NodeLogic
{
    public interface INodeLogicPool
    {
        void Initialize();
        void Terminate();
        NodeLogicBase GetLogic(NodeBase nodeBase);
        void Release<T>(T logic) where T : NodeLogicBase;
    }
}