using UnityEngine;
using VContainer;

namespace Cheats.Windows
{
    public abstract class DebugElement : MonoBehaviour
    {
        public virtual void Setup(IObjectResolver resolver)
        {
        }
    }
}