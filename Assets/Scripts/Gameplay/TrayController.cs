using System;
using System.Collections.Generic;
using NumberMatch.Data;
using NumberMatch.Pooling;
using UnityEngine;

namespace NumberMatch.Gameplay
{
    public class TrayController : MonoBehaviour
    {
        [SerializeField] private BlockPool blockPool;
        [SerializeField] private BlockVisualCatalog visualCatalog;
        [SerializeField] private SpriteRenderer trayBackgroundRenderer;
        [SerializeField] private Sprite slotSprite;

        [Header("Tray Layout")]
        [SerializeField] private Vector2 trayCenter = new Vector2(0f, -3.55f);
        [SerializeField] private float maxTrayWidth = 4.90f;
        [SerializeField] private float maxSlotSize = 0.86f;
        [SerializeField] private float slotGap = 0.10f;

        private readonly List<NumberBlock> trayBlocks = new List<NumberBlock>();
        private readonly HashSet<NumberBlock> arrivedBlocks = new HashSet<NumberBlock>();
        private readonly HashSet<NumberBlock> matchingBlocks = new HashSet<NumberBlock>();
        private readonly List<SpriteRenderer> slotRenderers = new List<SpriteRenderer>();

        private int capacity = 5;
        private float currentSlotSize = 0.80f;

        public event Action<int> OnMatchCleared;
        public event Action OnTraySettled;

        public int Capacity => capacity;
        public int OccupiedCount => trayBlocks.Count;
        public int ActiveNonMatchingCount => trayBlocks.Count - matchingBlocks.Count;
        public int PendingFlightCount => trayBlocks.Count - arrivedBlocks.Count;
        public bool HasAvailableSlot => ActiveNonMatchingCount < capacity;
        public bool IsFull => ActiveNonMatchingCount >= capacity;
        public bool IsBusy => matchingBlocks.Count > 0 || PendingFlightCount > 0;

        public void ConfigureReferences(
            BlockPool pool,
            BlockVisualCatalog catalog,
            SpriteRenderer bgRenderer,
            Sprite slotSpr)
        {
            blockPool = pool;
            visualCatalog = catalog;
            trayBackgroundRenderer = bgRenderer;
            slotSprite = slotSpr;
        }

        public void SetTrayVisualVisible(bool visible)
        {
            if (trayBackgroundRenderer != null)
            {
                trayBackgroundRenderer.gameObject.SetActive(visible);
            }

            for (int i = 0; i < slotRenderers.Count; i++)
            {
                if (slotRenderers[i] != null)
                {
                    slotRenderers[i].gameObject.SetActive(visible && i < capacity);
                }
            }
        }

        public void ClearAndConfigure(int newCapacity)
        {
            for (int i = 0; i < trayBlocks.Count; i++)
            {
                if (trayBlocks[i] != null && blockPool != null)
                {
                    blockPool.Release(trayBlocks[i]);
                }
            }

            trayBlocks.Clear();
            arrivedBlocks.Clear();
            matchingBlocks.Clear();

            capacity = Mathf.Clamp(newCapacity, 3, 7);
            RebuildSlotVisuals();
            SetTrayVisualVisible(true);
        }

        public Vector3 ReserveSlot(NumberBlock block, out float trayBlockWorldSize)
        {
            int insertIndex = FindInsertIndex(block.BlockNumber);
            trayBlocks.Insert(insertIndex, block);
            RefreshBlockTargets();

            trayBlockWorldSize = currentSlotSize * 0.88f;
            return GetSlotWorldPosition(insertIndex);
        }

        public void NotifyBlockArrived(NumberBlock block)
        {
            if (block == null || !trayBlocks.Contains(block))
            {
                return;
            }

            arrivedBlocks.Add(block);
            if (!TryResolveMatch())
            {
                CheckSettled();
            }
        }

        private int FindInsertIndex(int number)
        {
            int lastSameIndex = -1;
            for (int i = 0; i < trayBlocks.Count; i++)
            {
                NumberBlock existing = trayBlocks[i];
                if (!matchingBlocks.Contains(existing) && existing.BlockNumber == number)
                {
                    lastSameIndex = i;
                }
            }

            return lastSameIndex >= 0 ? lastSameIndex + 1 : trayBlocks.Count;
        }

        private bool TryResolveMatch()
        {
            Dictionary<int, List<NumberBlock>> readyByNumber = new Dictionary<int, List<NumberBlock>>();

            for (int i = 0; i < trayBlocks.Count; i++)
            {
                NumberBlock block = trayBlocks[i];
                if (!arrivedBlocks.Contains(block) || matchingBlocks.Contains(block))
                {
                    continue;
                }

                if (!readyByNumber.TryGetValue(block.BlockNumber, out List<NumberBlock> group))
                {
                    group = new List<NumberBlock>(3);
                    readyByNumber[block.BlockNumber] = group;
                }

                group.Add(block);
                if (group.Count == 3)
                {
                    TriggerMatchClear(group, block.BlockNumber);
                    return true;
                }
            }

            return false;
        }

        private void TriggerMatchClear(List<NumberBlock> triplet, int matchedNumber)
        {
            int remainingToPop = triplet.Count;

            for (int i = 0; i < triplet.Count; i++)
            {
                NumberBlock block = triplet[i];
                matchingBlocks.Add(block);
                block.PlayMatchPop(poppedBlock =>
                {
                    trayBlocks.Remove(poppedBlock);
                    arrivedBlocks.Remove(poppedBlock);
                    matchingBlocks.Remove(poppedBlock);

                    if (blockPool != null)
                    {
                        blockPool.Release(poppedBlock);
                    }

                    remainingToPop--;
                    if (remainingToPop == 0)
                    {
                        RefreshBlockTargets();
                        OnMatchCleared?.Invoke(matchedNumber);

                        if (!TryResolveMatch())
                        {
                            CheckSettled();
                        }
                    }
                });
            }
        }

        private void CheckSettled()
        {
            if (matchingBlocks.Count == 0 && arrivedBlocks.Count == trayBlocks.Count)
            {
                OnTraySettled?.Invoke();
            }
        }

        private void RefreshBlockTargets()
        {
            int visualSlot = 0;
            for (int i = 0; i < trayBlocks.Count; i++)
            {
                NumberBlock block = trayBlocks[i];
                if (block == null || matchingBlocks.Contains(block))
                {
                    continue;
                }

                Vector3 slotPos = GetSlotWorldPosition(Mathf.Min(visualSlot, capacity - 1));
                block.UpdateTraySlotTarget(slotPos);
                visualSlot++;
            }
        }

        private Vector3 GetSlotWorldPosition(int index)
        {
            float totalSlotsWidth = capacity * currentSlotSize + (capacity - 1) * slotGap;
            float startX = trayCenter.x - totalSlotsWidth * 0.5f + currentSlotSize * 0.5f;
            float x = startX + index * (currentSlotSize + slotGap);
            return new Vector3(x, trayCenter.y, 0f);
        }

        private void RebuildSlotVisuals()
        {
            float availableWidth = maxTrayWidth - 0.36f - (capacity - 1) * slotGap;
            currentSlotSize = Mathf.Min(availableWidth / capacity, maxSlotSize);

            float totalSlotsWidth = capacity * currentSlotSize + (capacity - 1) * slotGap;
            float frameWidth = totalSlotsWidth + 0.36f;
            float frameHeight = currentSlotSize + 0.32f;

            if (trayBackgroundRenderer != null)
            {
                trayBackgroundRenderer.transform.position = new Vector3(trayCenter.x, trayCenter.y, 0f);
                trayBackgroundRenderer.sortingOrder = 0;
                trayBackgroundRenderer.color = visualCatalog != null
                    ? visualCatalog.TrayBackgroundColor
                    : new Color(0.24f, 0.17f, 0.12f, 0.92f);

                trayBackgroundRenderer.drawMode = SpriteDrawMode.Sliced;
                trayBackgroundRenderer.size = new Vector2(frameWidth, frameHeight);
                trayBackgroundRenderer.transform.localScale = Vector3.one;
            }

            while (slotRenderers.Count < capacity)
            {
                GameObject slotObj = new GameObject($"TraySlot_{slotRenderers.Count + 1}");
                slotObj.transform.SetParent(transform, false);
                SpriteRenderer sr = slotObj.AddComponent<SpriteRenderer>();
                sr.sprite = slotSprite;
                sr.sortingOrder = 2;
                slotRenderers.Add(sr);
            }

            Color slotTint = visualCatalog != null
                ? visualCatalog.TraySlotColor
                : new Color(0.95f, 0.91f, 0.82f, 0.85f);

            for (int i = 0; i < slotRenderers.Count; i++)
            {
                bool active = i < capacity;
                slotRenderers[i].gameObject.SetActive(active);
                if (!active)
                {
                    continue;
                }

                slotRenderers[i].sprite = slotSprite;
                slotRenderers[i].color = slotTint;
                slotRenderers[i].transform.position = GetSlotWorldPosition(i);
                slotRenderers[i].drawMode = SpriteDrawMode.Sliced;
                slotRenderers[i].size = new Vector2(currentSlotSize, currentSlotSize);
                slotRenderers[i].transform.localScale = Vector3.one;
            }
        }
    }
}
