using System.Collections.Generic;
using UnityEngine;

namespace NumberMatch.Pooling
{
    public class ComponentPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Transform container;
        private readonly Stack<T> inactive = new Stack<T>();
        private readonly HashSet<T> active = new HashSet<T>();

        public int ActiveCount => active.Count;
        public int InactiveCount => inactive.Count;

        public ComponentPool(T prefab, Transform container, int initialCapacity = 0)
        {
            this.prefab = prefab;
            this.container = container;

            for (int i = 0; i < initialCapacity; i++)
            {
                T instance = CreateInstance();
                inactive.Push(instance);
            }
        }

        public T Get(Transform parent = null)
        {
            T instance = inactive.Count > 0 ? inactive.Pop() : CreateInstance();
            instance.transform.SetParent(parent != null ? parent : container, false);
            instance.gameObject.SetActive(true);
            active.Add(instance);

            if (instance is IPoolable poolable)
            {
                poolable.OnRentFromPool();
            }

            return instance;
        }

        public void Release(T instance)
        {
            if (instance == null || !active.Remove(instance))
            {
                return;
            }

            if (instance is IPoolable poolable)
            {
                poolable.OnReturnToPool();
            }

            instance.gameObject.SetActive(false);
            instance.transform.SetParent(container, false);
            inactive.Push(instance);
        }

        public void ReleaseAll()
        {
            List<T> snapshot = new List<T>(active);
            for (int i = 0; i < snapshot.Count; i++)
            {
                Release(snapshot[i]);
            }
        }

        private T CreateInstance()
        {
            T instance = Object.Instantiate(prefab, container);
            instance.gameObject.SetActive(false);
            return instance;
        }
    }
}
