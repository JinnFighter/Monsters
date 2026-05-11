using UnityEngine;
using UnityEngine.Events;

namespace Common.Timers
{
    public class StopwatchTimer : ITimer
    {
        public StopwatchTimer(float startTime, bool isAutoRestart = false)
        {
            StartTime = startTime;
            CurrentTime = startTime;
            IsAutoRestart = isAutoRestart;
        }

        public float StartTime { get; }
        public UnityEvent OnFinished { get; } = new();
        public UnityEvent<float> OnTick { get; } = new();
        public float CurrentTime { get; private set; }
        public bool IsRunning { get; private set; }
        
        public bool IsAutoRestart { get; private set; }

        public void Start()
        {
            IsRunning = true;
        }

        public void Reset()
        {
            CurrentTime = StartTime;
        }

        public void Stop()
        {
            IsRunning = false;
        }

        public void Tick(float deltaTime)
        {
            if (!IsRunning) return;

            CurrentTime = Mathf.Clamp(CurrentTime - deltaTime, 0f, CurrentTime);
            OnTick.Invoke(CurrentTime);
            if (CurrentTime <= 0f)
            {
                Stop();
                OnFinished.Invoke();
                if (IsAutoRestart)
                {
                    Reset();
                    Start();
                }
            }
        }
    }
}