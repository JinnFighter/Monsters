using UnityEngine;

namespace Common
{
    public class CustomLogger : MonoBehaviour
    {
        [field: SerializeField] public LoggerVars Vars { get; private set; }

        public static CustomLogger Instance { get; private set; }

        private void Awake()
        {
            DontDestroyOnLoad(this);
            if (Instance == null) Instance = this;
        }

        public void Log(string category, string message, params object[] args)
        {
            if (Vars.Categories.TryGetValue(category, out var value) && value)
                Debug.Log($"{category}: {string.Format(message, args)}");
        }
    }
}