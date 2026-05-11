namespace Common.Progressions
{
    public interface IProgressionService
    {
        void Initialize();
        void Terminate();
        IProgressionService Register<T>() where T : BaseProgression;
        T Get<T>() where T : BaseProgression;
        void Save();
    }
}