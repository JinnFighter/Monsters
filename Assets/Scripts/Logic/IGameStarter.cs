using UnityEngine.Events;

namespace Logic
{
    public interface IGameStarter
    {
        UnityEvent OnGameStarted { get; }
        UnityEvent OnGameStopped { get; }

        void StartGame();

        void StopGame();
    }
}