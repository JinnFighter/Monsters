namespace Common.Timers
{
    public interface ITimerService
    {
        StopwatchTimer CreateStopwatch(float startTime, bool isAutoRestart = false);
        void DestroyTimer(ITimer timer);
    }
}