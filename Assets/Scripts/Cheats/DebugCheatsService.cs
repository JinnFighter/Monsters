using System.Collections.Generic;
using Cheats.Windows;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Cheats
{
    public class DebugCheatsService : MonoBehaviour, IDebugCheatsService
    {
        [SerializeField] private Image _panelStartDebugs;
        [SerializeField] private List<DebugElement> _debugElements;

        [Inject] private IObjectResolver _objectResolver;
        public bool IsStartDebugOpen => _panelStartDebugs.gameObject.activeSelf;

        private void Start()
        {
            foreach (var debugElement in _debugElements) debugElement.Setup(_objectResolver);
        }

        public void ShowStartDebugPanel()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _panelStartDebugs.gameObject.SetActive(true);
#endif
        }

        public void HideStartDebugPanel()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _panelStartDebugs.gameObject.SetActive(false);
#endif
        }
    }
}