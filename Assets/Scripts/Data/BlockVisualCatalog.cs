using System;
using System.Collections.Generic;
using UnityEngine;

namespace NumberMatch.Data
{
    [Serializable]
    public struct NumberSpriteEntry
    {
        public int number;
        public Sprite sprite;
        public Color accentColor;
    }

    [CreateAssetMenu(fileName = "BlockVisualCatalog", menuName = "NumberMatch/Block Visual Catalog")]
    public class BlockVisualCatalog : ScriptableObject
    {
        [SerializeField] private List<NumberSpriteEntry> blockEntries = new List<NumberSpriteEntry>();
        [SerializeField] private Sprite arrowSprite;
        [SerializeField] private Color obstacleColor = new Color(0.45f, 0.31f, 0.20f, 1f);
        [SerializeField] private Color trayBackgroundColor = new Color(0.24f, 0.17f, 0.12f, 0.92f);
        [SerializeField] private Color traySlotColor = new Color(0.95f, 0.91f, 0.82f, 0.85f);

        public Sprite ArrowSprite => arrowSprite;
        public Color ObstacleColor => obstacleColor;
        public Color TrayBackgroundColor => trayBackgroundColor;
        public Color TraySlotColor => traySlotColor;

        public Sprite GetBlockSprite(int number)
        {
            for (int i = 0; i < blockEntries.Count; i++)
            {
                if (blockEntries[i].number == number)
                {
                    return blockEntries[i].sprite;
                }
            }
            return blockEntries.Count > 0 ? blockEntries[0].sprite : null;
        }

        public Color GetAccentColor(int number)
        {
            for (int i = 0; i < blockEntries.Count; i++)
            {
                if (blockEntries[i].number == number)
                {
                    return blockEntries[i].accentColor;
                }
            }
            return Color.white;
        }

        public void Configure(List<NumberSpriteEntry> entries, Sprite arrow)
        {
            blockEntries = entries;
            arrowSprite = arrow;
        }
    }
}
