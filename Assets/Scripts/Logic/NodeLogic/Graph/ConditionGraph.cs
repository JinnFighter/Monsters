using Logic.NodeLogic.Nodes.Conditions;
using UnityEngine;
using VContainer;
using XNode;

namespace Logic.NodeLogic.Graph
{
	[CreateAssetMenu]
	public class ConditionGraph : NodeGraph 
	{
        [SerializeField] private ConditionFinishNode _conditionNode;
        private INodeLogicPool _logicPool;
        private ConditionNodeLogicBase _conditionLogic;

        public void Initialize(IObjectResolver resolver)
        {
            _logicPool = resolver.Resolve<INodeLogicPool>();
            _conditionLogic = (ConditionNodeLogicBase)_logicPool.GetLogic(_conditionNode);
        }

        public void Terminate()
        {
	        if (_conditionLogic != null)
	        {
		        _logicPool.Release(_conditionLogic);
		        _conditionLogic = null;
	        }
        }
        
        public bool IsTriggered() => _conditionLogic.IsTriggered();
	}
}