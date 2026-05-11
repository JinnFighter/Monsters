using UnityEngine;

namespace Client.Config
{
    public class GameConfigService : IGameConfigService
    {
        public void Initialize()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
        }

        public void Terminate()
        {
        }
    }
}