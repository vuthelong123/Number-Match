using System;
using System.Collections.Generic;
using NumberMatch.Core;
using NumberMatch.Data;
using NumberMatch.Pooling;
using UnityEngine;

namespace NumberMatch.Gameplay
{
    public class BoardController : MonoBehaviour
    {
        [SerializeField] private BlockPool blockPool;
        [SerializeField] private ObstaclePool obstaclePool;
        [SerializeField] private BlockVisualCatalog visualCatalog;
        [SerializeField] private SpriteRenderer boardPadRenderer;
        [SerializeField] private Sprite obstacleSprite;

        [Header("Board Layout")]
        [SerializeField] private Vector2 boardCenter = new Vector2(0f, 0.35f);
        [SerializeField] private float maxBoardWidth = 4.65f;
        [SerializeField] private float maxBoardHeight = 5.10f;
        [SerializeField] private float maxCellSize = 1.15f;

        private readonly List<NumberBlock> boardBlocks = new List<NumberBlock>();
        private readonly List<ObstacleBlock> activeObstacles = new List<ObstacleBlock>();

        private int currentRows;
        private int currentCols;
        private float currentCellSize;
        private Bounds boardWorldBounds;

        public int RemainingBoardBlocks => boardBlocks.Count;

        public void ConfigureReferences(
            BlockPool pool,
            ObstaclePool obsPool,
            BlockVisualCatalog catalog,
            SpriteRenderer padRenderer,
            Sprite obsSprite)
        {
            blockPool = pool;
            obstaclePool = obsPool;
            visualCatalog = catalog;
            boardPadRenderer = padRenderer;
            obstacleSprite = obsSprite;
        }

        public void SetBoardVisualVisible(bool visible)
        {
            if (boardPadRenderer != null)
            {
                boardPadRenderer.gameObject.SetActive(visible);
            }
        }

        public void ClearBoard()
        {
            for (int i = 0; i < boardBlocks.Count; i++)
            {
                if (boardBlocks[i] != null)
                {
                    blockPool.Release(boardBlocks[i]);
                }
            }
            boardBlocks.Clear();

            for (int i = 0; i < activeObstacles.Count; i++)
            {
                if (activeObstacles[i] != null)
                {
                    obstaclePool.Release(activeObstacles[i]);
                }
            }
            activeObstacles.Clear();
        }

        public void BuildLevel(LevelData levelData)
        {
            ClearBoard();

            if (levelData == null)
            {
                return;
            }

            currentRows = Mathf.Max(1, levelData.rows);
            currentCols = Mathf.Max(1, levelData.cols);
            currentCellSize = Mathf.Min(maxBoardWidth / currentCols, maxBoardHeight / currentRows, maxCellSize);

            float boardWidth = currentCols * currentCellSize;
            float boardHeight = currentRows * currentCellSize;
            boardWorldBounds = new Bounds(boardCenter, new Vector3(boardWidth, boardHeight, 1f));

            UpdateBoardPadVisual(boardWidth, boardHeight);
            SetBoardVisualVisible(true);

            if (levelData.obstacles != null && obstaclePool != null)
            {
                for (int i = 0; i < levelData.obstacles.Length; i++)
                {
                    GridCoord coord = levelData.obstacles[i];
                    ObstacleBlock obstacle = obstaclePool.Get(transform);
                    Vector3 worldPos = GridToWorld(coord.x, coord.y);
                    Color tint = Color.white;
                    obstacle.Setup(worldPos, currentCellSize, obstacleSprite, tint);
                    activeObstacles.Add(obstacle);
                }
            }

            if (levelData.blocks != null && blockPool != null)
            {
                Sprite arrowSprite = visualCatalog != null ? visualCatalog.ArrowSprite : null;
                for (int i = 0; i < levelData.blocks.Length; i++)
                {
                    BlockSpawnData spawn = levelData.blocks[i];
                    NumberBlock block = blockPool.Get(transform);
                    MoveDirection dir = MoveDirectionUtility.Parse(spawn.direction);
                    Sprite blockSprite = visualCatalog != null ? visualCatalog.GetBlockSprite(spawn.number) : null;
                    Vector3 worldPos = GridToWorld(spawn.x, spawn.y);

                    block.Setup(
                        spawn.number,
                        dir,
                        new Vector2Int(spawn.x, spawn.y),
                        worldPos,
                        currentCellSize,
                        blockSprite,
                        arrowSprite);

                    boardBlocks.Add(block);
                }
            }

            // Ensure Physics2D broadphase reflects freshly placed colliders immediately.
            Physics2D.SyncTransforms();
        }

        public bool TryInteractWithBlock(NumberBlock block, TrayController tray, Action onBlockLaunched)
        {
            if (block == null || block.State != BlockState.OnBoard || !boardBlocks.Contains(block))
            {
                return false;
            }

            float maxCastDistance = Mathf.Max(boardWorldBounds.size.x, boardWorldBounds.size.y) + currentCellSize;
            if (block.CheckBlockedPath(maxCastDistance, out RaycastHit2D blockerHit))
            {
                block.PlayBlockedBump(blockerHit);
                return false;
            }

            if (tray == null || !tray.HasAvailableSlot)
            {
                return false;
            }

            boardBlocks.Remove(block);
            Vector2 exitPoint = ComputeBoardExitPoint(block.transform.position, block.Direction);
            Vector3 reservedSlotPos = tray.ReserveSlot(block, out float trayBlockSize);

            block.LaunchAndFlyToTray(exitPoint, reservedSlotPos, trayBlockSize, arrivedBlock =>
            {
                tray.NotifyBlockArrived(arrivedBlock);
            });

            onBlockLaunched?.Invoke();
            return true;
        }

        public bool HasAnyMovableBlock()
        {
            Physics2D.SyncTransforms();
            float maxCastDistance = Mathf.Max(boardWorldBounds.size.x, boardWorldBounds.size.y) + currentCellSize;

            for (int i = 0; i < boardBlocks.Count; i++)
            {
                NumberBlock block = boardBlocks[i];
                if (block == null || block.State != BlockState.OnBoard)
                {
                    continue;
                }

                if (!block.CheckBlockedPath(maxCastDistance, out _))
                {
                    return true;
                }
            }

            return false;
        }

        private Vector3 GridToWorld(int x, int y)
        {
            float startX = boardCenter.x - (currentCols - 1) * 0.5f * currentCellSize;
            float startY = boardCenter.y - (currentRows - 1) * 0.5f * currentCellSize;
            return new Vector3(startX + x * currentCellSize, startY + y * currentCellSize, 0f);
        }

        private Vector2 ComputeBoardExitPoint(Vector3 blockWorldPos, MoveDirection direction)
        {
            float margin = currentCellSize * 0.45f;
            switch (direction)
            {
                case MoveDirection.Up:
                    return new Vector2(blockWorldPos.x, boardWorldBounds.max.y + margin);
                case MoveDirection.Down:
                    return new Vector2(blockWorldPos.x, boardWorldBounds.min.y - margin);
                case MoveDirection.Left:
                    return new Vector2(boardWorldBounds.min.x - margin, blockWorldPos.y);
                case MoveDirection.Right:
                    return new Vector2(boardWorldBounds.max.x + margin, blockWorldPos.y);
                default:
                    return blockWorldPos;
            }
        }

        private void UpdateBoardPadVisual(float boardWidth, float boardHeight)
        {
            if (boardPadRenderer == null)
            {
                return;
            }

            boardPadRenderer.transform.position = new Vector3(boardCenter.x, boardCenter.y, 0f);
            boardPadRenderer.sortingOrder = -2;
            boardPadRenderer.color = new Color(0.16f, 0.40f, 0.16f, 0.30f);

            float padW = boardWidth + 0.36f;
            float padH = boardHeight + 0.36f;
            boardPadRenderer.drawMode = SpriteDrawMode.Sliced;
            boardPadRenderer.size = new Vector2(padW, padH);
            boardPadRenderer.transform.localScale = Vector3.one;
        }
    }
}
