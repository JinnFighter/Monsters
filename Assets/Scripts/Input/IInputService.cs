using UnityEngine.InputSystem;

namespace Input
{
    public interface IInputService
    {
        InputAction GetAction(string actionName);
    }
}
