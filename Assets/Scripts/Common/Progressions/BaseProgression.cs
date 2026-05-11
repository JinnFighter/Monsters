namespace Common.Progressions
{
    public abstract class BaseProgression
    {
        public abstract string FilePath { get; }

        public abstract string Export();

        public abstract void Import(string gameDataText);
    }
}