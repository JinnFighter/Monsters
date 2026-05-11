using UnityEngine;
using UnityEngine.UI;

namespace Cheats.Windows
{
    [RequireComponent(typeof(Button))]
    public class DebugButton : DebugElement
    {
        private Button _button;

        private void Start()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(HandleButtonClick);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(HandleButtonClick);
        }

        private void HandleButtonClick()
        {
            ClickInner();
        }

        protected virtual void ClickInner()
        {
        }
    }
}