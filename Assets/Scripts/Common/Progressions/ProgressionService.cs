using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Common.Progressions
{
    public class ProgressionService : IProgressionService
    {
        private readonly Dictionary<Type, BaseProgression> _progressions = new();
        

        public void Initialize()
        {
            LoadProgressions();
        }

        public void Terminate()
        {
            SaveProgressions();
        }

        public IProgressionService Register<T>() where T : BaseProgression
        {
            _progressions[typeof(T)] = Activator.CreateInstance<T>();
            return this;
        }

        public T Get<T>() where T : BaseProgression
        {
            return (T)_progressions[typeof(T)];
        }

        public void Save()
        {
            SaveProgressions();
        }

        private void LoadProgressions()
        {
            foreach (var kvp in _progressions) LoadProgression(kvp.Value);
        }

        private void SaveProgressions()
        {
            foreach (var kvp in _progressions) SaveProgression(kvp.Value);
        }

        private void LoadProgression(BaseProgression progression)
        {
            var dataPath = $"{Application.persistentDataPath}/{progression.FilePath}.json";
            if (File.Exists(dataPath))
            {
                //Load progression
                var progressionDataText = File.ReadAllText(dataPath);
                progression.Import(progressionDataText);
            }
            else
            {
                //create file
                File.CreateText(dataPath).Close();
            }
        }

        private void SaveProgression(BaseProgression progression)
        {
            var dataPath = $"{Application.persistentDataPath}/{progression.FilePath}.json";
            if (!File.Exists(dataPath))
                //create file
                File.CreateText(dataPath).Close();

            //Save progression

            var text = progression.Export();
            File.WriteAllText(dataPath, text);
        }
    }
}