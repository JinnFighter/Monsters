using UnityEngine;
using UnityEngine.Events;

namespace Logic
{
    public class GameStarter : IGameStarter
    {
        public UnityEvent OnGameStarted { get; } = new();
        public UnityEvent OnGameStopped { get; } = new();

        public void StartGame()
        {
            OnGameStarted.Invoke();
        }

        public void StopGame()
        {
            OnGameStopped.Invoke();
            Application.Quit();
        }
    }
}