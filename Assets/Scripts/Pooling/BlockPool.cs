using NumberMatch.Gameplay;
using UnityEngine;

namespace NumberMatch.Pooling
{
    public class BlockPool : MonoBehaviour
    {
        [SerializeField] private NumberBlock blockPrefab;
        [SerializeField] private int prewarmCount = 24;

        private ComponentPool<NumberBlock> pool;

        public int ActiveCount => pool != null ? pool.ActiveCount : 0;
        public int AvailableCount => pool != null ? pool.InactiveCount : 0;

        private void Awake()
        {
            EnsureInitialized();
        }

        public void Configure(NumberBlock prefab, int initialCount = 24)
        {
            blockPrefab = prefab;
            prewarmCount = initialCount;
        }

        private void EnsureInitialized()
        {
            if (pool == null && blockPrefab != null)
            {
                pool = new ComponentPool<NumberBlock>(blockPrefab, transform, prewarmCount);
            }
        }

        public NumberBlock Get(Transform parent = null)
        {
            EnsureInitialized();
            return pool != null ? pool.Get(parent) : null;
        }

        public void Release(NumberBlock block)
        {
            pool?.Release(block);
        }

        public void ReleaseAll()
        {
            pool?.ReleaseAll();
        }
    }
}
