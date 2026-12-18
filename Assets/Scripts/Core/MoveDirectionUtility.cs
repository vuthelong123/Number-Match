using System;
using UnityEngine;

namespace NumberMatch.Core
{
    public static class MoveDirectionUtility
    {
        public static Vector2 ToVector2(MoveDirection direction)
        {
            switch (direction)
            {
                case MoveDirection.Up: return Vector2.up;
                case MoveDirection.Down: return Vector2.down;
                case MoveDirection.Left: return Vector2.left;
                case MoveDirection.Right: return Vector2.right;
                default: return Vector2.up;
            }
        }

        public static Vector2Int ToGridOffset(MoveDirection direction)
        {
            switch (direction)
            {
                case MoveDirection.Up: return Vector2Int.up;
                case MoveDirection.Down: return Vector2Int.down;
                case MoveDirection.Left: return Vector2Int.left;
                case MoveDirection.Right: return Vector2Int.right;
                default: return Vector2Int.up;
            }
        }

        /// <summary>
        /// Arrow 0.png points LEFT by default, so rotation is computed relative to Left = 0 deg.
        /// </summary>
        public static float ToArrowAngleZ(MoveDirection direction)
        {
            switch (direction)
            {
                case MoveDirection.Left: return 0f;
                case MoveDirection.Down: return 90f;
                case MoveDirection.Right: return 180f;
                case MoveDirection.Up: return -90f;
                default: return 0f;
            }
        }

        public static MoveDirection Parse(string raw)
        {
            if (!string.IsNullOrEmpty(raw) && Enum.TryParse(raw.Trim(), true, out MoveDirection parsed))
            {
                return parsed;
            }
            return MoveDirection.Up;
        }
    }
}
