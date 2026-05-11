using System;
using UnityEngine;

namespace Common.Progressions
{
    public abstract class Progression<TData> : BaseProgression where TData : GameData
    {
        public override string Export()
        {
            var data = Activator.CreateInstance<TData>();
            ExportInner(data);
            return JsonUtility.ToJson(data);
        }

        public override void Import(string gameDataText)
        {
            var data = JsonUtility.FromJson<TData>(gameDataText);
            if (data == null) return;

            ImportInner(data);
        }

        protected virtual void ExportInner(TData gameData)
        {
        }

        protected virtual void ImportInner(TData gameData)
        {
        }
    }
}