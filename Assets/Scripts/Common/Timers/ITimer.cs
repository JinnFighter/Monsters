using UnityEngine.Events;

namespace Common.Timers
{
    public interface ITimer
    {
        UnityEvent<float> OnTick { get; }
        float CurrentTime { get; }
        bool IsRunning { get; }
        void Start();
        void Reset();
        void Stop();
        void Tick(float deltaTime);
    }
}