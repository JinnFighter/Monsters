using TMPro;
using UnityEngine;

namespace Cheats.Windows
{
    public class DebugDropdown : DebugElement
    {
        [SerializeField] private TMP_Dropdown _dropdown;

        private void Start()
        {
            _dropdown.onValueChanged.AddListener(HandleValueChanged);
        }

        protected virtual void HandleValueChanged(int arg0)
        {
            
        }

        private void OnDestroy()
        {
            _dropdown.onValueChanged.RemoveListener(HandleValueChanged);
        }
    }
}