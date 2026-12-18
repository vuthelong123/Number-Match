using System.Collections.Generic;
using UnityEngine;

namespace NumberMatch.Data
{
    public static class LevelLoader
    {
        public const string DefaultLevelsResourcePath = "Levels";

        /// <summary>
        /// Dynamically discovers and loads every JSON level file in Resources/Levels.
        /// Adding Level_06.json automatically adds level 6 with zero code modifications.
        /// </summary>
        public static List<LevelData> LoadAllLevels(string resourceFolder = DefaultLevelsResourcePath)
        {
            TextAsset[] assets = Resources.LoadAll<TextAsset>(resourceFolder);
            List<LevelData> levels = new List<LevelData>(assets.Length);

            for (int i = 0; i < assets.Length; i++)
            {
                TextAsset asset = assets[i];
                if (asset == null || string.IsNullOrWhiteSpace(asset.text))
                {
                    continue;
                }

                LevelData parsed = JsonUtility.FromJson<LevelData>(asset.text);
                if (parsed == null || parsed.blocks == null || parsed.blocks.Length == 0)
                {
                    Debug.LogWarning($"[LevelLoader] Skipped invalid or empty level asset: {asset.name}");
                    continue;
                }

                if (parsed.trayCapacity <= 0)
                {
                    parsed.trayCapacity = 5;
                }

                levels.Add(parsed);
            }

            levels.Sort((a, b) => a.levelNumber.CompareTo(b.levelNumber));
            return levels;
        }
    }
}
