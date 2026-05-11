using UnityEngine;

namespace Common.Audio
{
    public class AudioService : MonoBehaviour, IAudioService
    {
        public static AudioService Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            
            DontDestroyOnLoad(this);
        }
    }
}
