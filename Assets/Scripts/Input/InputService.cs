using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    public class InputService : MonoBehaviour, IInputService
    {
        [SerializeField] private PlayerInput _playerInput;

        private void Start()
        {
            _playerInput.ActivateInput();
        }

        public InputAction GetAction(string actionName)
        {
            return _playerInput.actions[actionName];
        }
    }
}