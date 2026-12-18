using System;

namespace NumberMatch.Data
{
    [Serializable]
    public class LevelData
    {
        public int levelNumber;
        public string levelName;
        public int rows;
        public int cols;
        public int trayCapacity = 5;
        public GridCoord[] obstacles;
        public BlockSpawnData[] blocks;
    }
}
