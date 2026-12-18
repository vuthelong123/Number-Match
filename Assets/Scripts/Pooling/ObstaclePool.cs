using NumberMatch.Gameplay;
using UnityEngine;

namespace NumberMatch.Pooling
{
    public class ObstaclePool : MonoBehaviour
    {
        [SerializeField] private ObstacleBlock obstaclePrefab;
        [SerializeField] private int prewarmCount = 8;

        private ComponentPool<ObstacleBlock> pool;

        public int ActiveCount => pool != null ? pool.ActiveCount : 0;

        private void Awake()
        {
            EnsureInitialized();
        }

        public void Configure(ObstacleBlock prefab, int initialCount = 8)
        {
            obstaclePrefab = prefab;
            prewarmCount = initialCount;
        }

        private void EnsureInitialized()
        {
            if (pool == null && obstaclePrefab != null)
            {
                pool = new ComponentPool<ObstacleBlock>(obstaclePrefab, transform, prewarmCount);
            }
        }

        public ObstacleBlock Get(Transform parent = null)
        {
            EnsureInitialized();
            return pool != null ? pool.Get(parent) : null;
        }

        public void Release(ObstacleBlock obstacle)
        {
            pool?.Release(obstacle);
        }

        public void ReleaseAll()
        {
            pool?.ReleaseAll();
        }
    }
}
