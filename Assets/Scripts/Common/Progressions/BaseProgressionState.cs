using System;

namespace Common.Progressions
{
    public abstract class BaseProgressionState<V> : IGameDataExporter<V> where V : GameData
    {
        public V Export()
        {
            var v = Activator.CreateInstance<V>();
            ExportInner(v);
            return v;
        }

        public void Import(V gameData)
        {
            ImportInner(gameData);
        }

        protected virtual void ExportInner(V gameData)
        {
        }

        protected virtual void ImportInner(V gameData)
        {
        }
    }
}