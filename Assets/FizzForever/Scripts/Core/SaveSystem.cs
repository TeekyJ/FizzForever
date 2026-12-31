using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FizzForever.Core
{
    /// <summary>Everything that is kept between runs.</summary>
    [Serializable]
    public class SaveData
    {
        public int coins;
        public int totalRuns;
        public int totalKills;
        public float bestTime;
        public int bestLevel;
        public int bestStreak;

        public string selectedFighter = "fizz";

        public List<string> unlockedFighters = new List<string>();
        public List<int> upgradeLevels = new List<int>();
    }

    /// <summary>
    /// Reads and writes the progress file. The file lives next to the player
    /// data folder so it survives updates of the game.
    /// </summary>
    public static class SaveSystem
    {
        private const string FileName = "fizzforever_save.json";

        private static SaveData _data;

        /// <summary>The current save data, loaded on first access.</summary>
        public static SaveData Data
        {
            get
            {
                if (_data == null) Load();
                return _data;
            }
        }

        /// <summary>Path of the save file.</summary>
        public static string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        /// <summary>Reads the save file from disk.</summary>
        public static SaveData Load()
        {
            if (_data != null) return _data;

            try
            {
                if (File.Exists(SavePath))
                {
                    string json = File.ReadAllText(SavePath);
                    _data = JsonUtility.FromJson<SaveData>(json);
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Fizz Forever: could not read the save file. " + exception.Message);
            }

            if (_data == null) _data = new SaveData();

            if (_data.unlockedFighters == null) _data.unlockedFighters = new List<string>();
            if (_data.upgradeLevels == null) _data.upgradeLevels = new List<int>();
            if (!string.IsNullOrEmpty(_data.selectedFighter) && !_data.unlockedFighters.Contains(_data.selectedFighter))
            {
                _data.selectedFighter = "fizz";
            }

            return _data;
        }

        /// <summary>Writes the save file to disk.</summary>
        public static void Save()
        {
            if (_data == null) return;

            try
            {
                File.WriteAllText(SavePath, JsonUtility.ToJson(_data, true));
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Fizz Forever: could not write the save file. " + exception.Message);
            }
        }

        /// <summary>Throws the progress away.</summary>
        public static void Reset()
        {
            _data = new SaveData();
            Save();
        }
    }
}
