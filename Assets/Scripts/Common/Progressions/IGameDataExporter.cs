namespace Common.Progressions
{
    public interface IGameDataExporter<T> where T : BaseGameData
    {
        T Export();
        void Import(T gameData);
    }
}