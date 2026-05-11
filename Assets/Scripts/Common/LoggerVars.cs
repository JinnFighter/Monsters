using ArtificeToolkit.Runtime.SerializedDictionary;
using UnityEngine;

namespace Common
{
    public class LoggerVars : ScriptableObject
    {
        [field: SerializeField] public SerializedDictionary<string, bool> Categories { get; private set; }
    }
}
