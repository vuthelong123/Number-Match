using System.Collections;
using NumberMatch.Pooling;
using UnityEngine;

namespace NumberMatch.Gameplay
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class ObstacleBlock : MonoBehaviour, IPoolable
    {
        private SpriteRenderer spriteRenderer;
        private BoxCollider2D boxCollider;
        private Rigidbody2D rb2d;
        private Vector3 homePosition;
        private Coroutine shakeRoutine;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            boxCollider = GetComponent<BoxCollider2D>();
            rb2d = GetComponent<Rigidbody2D>();
            ConfigurePhysics();
        }

        private void ConfigurePhysics()
        {
            if (rb2d != null)
            {
                rb2d.bodyType = RigidbodyType2D.Static;
                rb2d.gravityScale = 0f;
            }
        }

        public void Setup(Vector3 worldPos, float cellSize, Sprite sprite, Color tint)
        {
            homePosition = worldPos;
            transform.position = worldPos;
            transform.rotation = Quaternion.identity;

            if (spriteRenderer != null)
            {
                if (sprite != null)
                {
                    spriteRenderer.sprite = sprite;
                }
                spriteRenderer.color = tint;
                spriteRenderer.sortingOrder = 8;

                Vector2 spriteSize = spriteRenderer.sprite != null
                    ? (Vector2)spriteRenderer.sprite.bounds.size
                    : Vector2.one;

                float targetSize = cellSize * 0.88f;
                float scaleX = spriteSize.x > 0.001f ? targetSize / spriteSize.x : targetSize;
                float scaleY = spriteSize.y > 0.001f ? targetSize / spriteSize.y : targetSize;
                transform.localScale = new Vector3(scaleX, scaleY, 1f);

                if (boxCollider != null)
                {
                    boxCollider.size = spriteSize * 0.90f;
                    boxCollider.offset = Vector2.zero;
                    boxCollider.enabled = true;
                }
            }
        }

        public void PlayBumpReaction(Vector2 pushDirection)
        {
            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            if (shakeRoutine != null)
            {
                StopCoroutine(shakeRoutine);
                transform.position = homePosition;
            }
            shakeRoutine = StartCoroutine(ShakeCoroutine(pushDirection.normalized));
        }

        private IEnumerator ShakeCoroutine(Vector2 pushDir)
        {
            Vector3 bumpPos = homePosition + (Vector3)(pushDir * 0.06f);
            float duration = 0.14f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float wave = Mathf.Sin(t * Mathf.PI);
                transform.position = Vector3.Lerp(homePosition, bumpPos, wave);
                yield return null;
            }

            transform.position = homePosition;
            shakeRoutine = null;
        }

        public void OnRentFromPool()
        {
            ConfigurePhysics();
            if (boxCollider != null)
            {
                boxCollider.enabled = true;
            }
        }

        public void OnReturnToPool()
        {
            if (shakeRoutine != null)
            {
                StopCoroutine(shakeRoutine);
                shakeRoutine = null;
            }
            if (boxCollider != null)
            {
                boxCollider.enabled = false;
            }
        }
    }
}
