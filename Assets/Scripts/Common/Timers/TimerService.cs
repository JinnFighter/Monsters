using System.Collections.Generic;
using Unity.Plastic.Antlr3.Runtime.Misc;
using UnityEngine;

namespace Common.Timers
{
    public class TimerService : MonoBehaviour, ITimerService
    {
        private readonly Dictionary<ITimer, Func<ITimer, bool>> _timers = new();

        private void Update()
        {
            UpdateInner();
        }

        public StopwatchTimer CreateStopwatch(float startTime, bool isAutoRestart = false)
        {
            var stopwatch = new StopwatchTimer(startTime, isAutoRestart);
            _timers[stopwatch] = timer => timer.IsRunning;
            return stopwatch;
        }

        public void DestroyTimer(ITimer timer)
        {
            if (!_timers.TryGetValue(timer, out _))
            {
                return;
            }
            
            timer.Stop();
            _timers.Remove(timer);
        }

        private void UpdateInner()
        {
            foreach (var timer in _timers)
            {
                if (!timer.Value(timer.Key))
                    continue;

                timer.Key.Tick(Time.deltaTime);
            }
        }
    }
}