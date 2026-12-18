using System;
using System.Collections;
using NumberMatch.Core;
using NumberMatch.Pooling;
using UnityEngine;

namespace NumberMatch.Gameplay
{
    public enum BlockState
    {
        OnBoard,
        Bumping,
        Launching,
        FlyingToTray,
        InTray,
        Matching
    }

    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class NumberBlock : MonoBehaviour, IPoolable
    {
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private SpriteRenderer arrowRenderer;
        [SerializeField] private float launchSpeed = 14f;
        [SerializeField] private float trayGlideSpeed = 16f;
        [SerializeField] private float bumpSpeed = 10f;

        private BoxCollider2D boxCollider;
        private Rigidbody2D rb2d;

        private Vector3 homePosition;
        private Vector3 boardScale;
        private Vector3 trayTargetPosition;
        private Vector3 trayTargetScale;
        private float cellSize;

        private Coroutine activeRoutine;
        private Coroutine recoilRoutine;

        public int BlockNumber { get; private set; }
        public MoveDirection Direction { get; private set; }
        public Vector2Int GridPosition { get; private set; }
        public BlockState State { get; private set; } = BlockState.OnBoard;

        private void Awake()
        {
            if (bodyRenderer == null)
            {
                bodyRenderer = GetComponent<SpriteRenderer>();
            }
            boxCollider = GetComponent<BoxCollider2D>();
            rb2d = GetComponent<Rigidbody2D>();
            ConfigurePhysics();
        }

        private void ConfigurePhysics()
        {
            if (rb2d != null)
            {
                rb2d.bodyType = RigidbodyType2D.Kinematic;
                rb2d.gravityScale = 0f;
                rb2d.freezeRotation = true;
                rb2d.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb2d.interpolation = RigidbodyInterpolation2D.Interpolate;
            }
        }

        public void SetRenderers(SpriteRenderer body, SpriteRenderer arrow)
        {
            bodyRenderer = body;
            arrowRenderer = arrow;
        }

        public void Setup(
            int number,
            MoveDirection direction,
            Vector2Int gridPos,
            Vector3 worldPos,
            float cellSizeWorld,
            Sprite blockSprite,
            Sprite arrowSprite)
        {
            StopAllActiveCoroutines();

            BlockNumber = number;
            Direction = direction;
            GridPosition = gridPos;
            homePosition = worldPos;
            cellSize = cellSizeWorld;
            State = BlockState.OnBoard;

            transform.position = worldPos;
            transform.rotation = Quaternion.identity;

            if (rb2d != null)
            {
                rb2d.position = worldPos;
                rb2d.linearVelocity = Vector2.zero;
            }

            Vector2 spriteSize = Vector2.one;
            if (bodyRenderer != null)
            {
                bodyRenderer.sprite = blockSprite;
                bodyRenderer.color = Color.white;
                bodyRenderer.sortingOrder = 10;

                if (blockSprite != null)
                {
                    spriteSize = blockSprite.bounds.size;
                }
            }

            float targetWorldSize = cellSize * 0.90f;
            float uniformScale = spriteSize.x > 0.001f ? targetWorldSize / spriteSize.x : targetWorldSize;
            boardScale = new Vector3(uniformScale, uniformScale, 1f);
            transform.localScale = boardScale;

            if (boxCollider != null)
            {
                // Slightly inset collider so adjacent parallel lanes never scrape during BoxCast.
                boxCollider.size = spriteSize * 0.84f;
                boxCollider.offset = Vector2.zero;
                boxCollider.enabled = true;
            }

            SetupArrowVisual(arrowSprite, spriteSize);
        }

        private void SetupArrowVisual(Sprite arrowSprite, Vector2 bodySpriteSize)
        {
            if (arrowRenderer == null)
            {
                return;
            }

            arrowRenderer.gameObject.SetActive(true);
            arrowRenderer.sprite = arrowSprite;
            arrowRenderer.color = Color.white;
            arrowRenderer.sortingOrder = 12;

            float arrowScale = 0.50f;
            if (arrowSprite != null && arrowSprite.bounds.size.x > 0.001f)
            {
                float desiredLocalWidth = bodySpriteSize.x * 0.26f;
                arrowScale = desiredLocalWidth / arrowSprite.bounds.size.x;
            }

            Vector2 dirVec = MoveDirectionUtility.ToVector2(Direction);
            float offsetDist = bodySpriteSize.x * 0.38f;
            arrowRenderer.transform.localPosition = new Vector3(dirVec.x * offsetDist, dirVec.y * offsetDist, 0f);
            arrowRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, MoveDirectionUtility.ToArrowAngleZ(Direction));
            arrowRenderer.transform.localScale = new Vector3(arrowScale, arrowScale, 1f);
        }

        /// <summary>
        /// Uses 2D Physics BoxCast along the block's arrow direction to check for blocking tiles or obstacles.
        /// </summary>
        public bool CheckBlockedPath(float maxCheckDistance, out RaycastHit2D nearestHit)
        {
            nearestHit = default;
            if (boxCollider == null)
            {
                return false;
            }

            Vector2 dir = MoveDirectionUtility.ToVector2(Direction);
            Vector2 origin = rb2d != null ? rb2d.position : (Vector2)transform.position;
            Vector2 worldColliderSize = new Vector2(
                boxCollider.size.x * Mathf.Abs(transform.lossyScale.x),
                boxCollider.size.y * Mathf.Abs(transform.lossyScale.y));

            // Cast a box narrower than one cell so blocks in neighboring lanes do not false-trigger.
            Vector2 castSize = worldColliderSize * 0.70f;
            RaycastHit2D[] hits = Physics2D.BoxCastAll(origin, castSize, 0f, dir, maxCheckDistance);

            float closestDist = float.MaxValue;
            bool foundBlocker = false;

            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit2D hit = hits[i];
                if (hit.collider == null || hit.collider == boxCollider || hit.collider.isTrigger)
                {
                    continue;
                }

                bool isBlocker = hit.collider.GetComponent<NumberBlock>() != null
                              || hit.collider.GetComponent<ObstacleBlock>() != null;
                if (!isBlocker)
                {
                    continue;
                }

                if (hit.distance < closestDist)
                {
                    closestDist = hit.distance;
                    nearestHit = hit;
                    foundBlocker = true;
                }
            }

            return foundBlocker;
        }

        public void PlayBlockedBump(RaycastHit2D hitInfo)
        {
            if (State != BlockState.OnBoard)
            {
                return;
            }

            StopAllActiveCoroutines();
            activeRoutine = StartCoroutine(BlockedBumpCoroutine(hitInfo));
        }

        private IEnumerator BlockedBumpCoroutine(RaycastHit2D hitInfo)
        {
            State = BlockState.Bumping;
            Vector2 dir = MoveDirectionUtility.ToVector2(Direction);
            float lungeDist = Mathf.Clamp(hitInfo.distance + 0.08f, 0.14f, cellSize * 0.85f);
            Vector2 startPos = homePosition;
            Vector2 bumpTarget = startPos + dir * lungeDist;

            yield return MoveKinematicRoutine(startPos, bumpTarget, bumpSpeed);

            if (hitInfo.collider != null)
            {
                NumberBlock blockingBlock = hitInfo.collider.GetComponent<NumberBlock>();
                if (blockingBlock != null)
                {
                    blockingBlock.PlayBumpRecoil(dir);
                }
                else
                {
                    ObstacleBlock blockingObstacle = hitInfo.collider.GetComponent<ObstacleBlock>();
                    if (blockingObstacle != null)
                    {
                        blockingObstacle.PlayBumpReaction(dir);
                    }
                }
            }

            yield return MoveKinematicRoutine(bumpTarget, startPos, bumpSpeed * 1.15f);

            transform.position = homePosition;
            if (rb2d != null)
            {
                rb2d.position = homePosition;
            }
            State = BlockState.OnBoard;
            activeRoutine = null;
        }

        public void PlayBumpRecoil(Vector2 pushDirection)
        {
            if (State != BlockState.OnBoard || !gameObject.activeInHierarchy)
            {
                return;
            }

            if (recoilRoutine != null)
            {
                StopCoroutine(recoilRoutine);
                transform.position = homePosition;
                if (rb2d != null)
                {
                    rb2d.position = homePosition;
                }
            }
            recoilRoutine = StartCoroutine(RecoilCoroutine(pushDirection.normalized));
        }

        private IEnumerator RecoilCoroutine(Vector2 pushDir)
        {
            Vector3 pushed = homePosition + (Vector3)(pushDir * 0.08f);
            float duration = 0.14f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float wave = Mathf.Sin(Mathf.Clamp01(elapsed / duration) * Mathf.PI);
                Vector3 pos = Vector3.Lerp(homePosition, pushed, wave);
                transform.position = pos;
                if (rb2d != null)
                {
                    rb2d.position = pos;
                }
                yield return null;
            }

            transform.position = homePosition;
            if (rb2d != null)
            {
                rb2d.position = homePosition;
            }
            recoilRoutine = null;
        }

        public void LaunchAndFlyToTray(
            Vector2 boardExitPoint,
            Vector3 initialTraySlotPos,
            float trayBlockWorldSize,
            Action<NumberBlock> onArrivedInTray)
        {
            StopAllActiveCoroutines();
            State = BlockState.Launching;

            // Disable collider immediately so blocks behind can launch without waiting.
            if (boxCollider != null)
            {
                boxCollider.enabled = false;
            }

            if (bodyRenderer != null)
            {
                bodyRenderer.sortingOrder = 20;
            }
            if (arrowRenderer != null)
            {
                arrowRenderer.sortingOrder = 22;
            }

            trayTargetPosition = initialTraySlotPos;
            Vector2 spriteSize = bodyRenderer != null && bodyRenderer.sprite != null
                ? (Vector2)bodyRenderer.sprite.bounds.size
                : Vector2.one;
            float trayScale = spriteSize.x > 0.001f ? trayBlockWorldSize / spriteSize.x : trayBlockWorldSize;
            trayTargetScale = new Vector3(trayScale, trayScale, 1f);

            activeRoutine = StartCoroutine(LaunchThenGlideRoutine(boardExitPoint, onArrivedInTray));
        }

        public void UpdateTraySlotTarget(Vector3 newTargetPos)
        {
            trayTargetPosition = newTargetPos;
            if (State == BlockState.InTray && gameObject.activeInHierarchy)
            {
                if (activeRoutine != null)
                {
                    StopCoroutine(activeRoutine);
                }
                activeRoutine = StartCoroutine(SlideInTrayRoutine());
            }
        }

        private IEnumerator LaunchThenGlideRoutine(Vector2 exitPoint, Action<NumberBlock> onArrived)
        {
            Vector2 startPos = rb2d != null ? rb2d.position : (Vector2)transform.position;
            yield return MoveKinematicRoutine(startPos, exitPoint, launchSpeed);

            State = BlockState.FlyingToTray;
            if (arrowRenderer != null)
            {
                arrowRenderer.gameObject.SetActive(false);
            }

            while (Vector3.Distance(transform.position, trayTargetPosition) > 0.015f)
            {
                transform.position = Vector3.MoveTowards(transform.position, trayTargetPosition, trayGlideSpeed * Time.deltaTime);
                transform.localScale = Vector3.Lerp(transform.localScale, trayTargetScale, 14f * Time.deltaTime);
                yield return null;
            }

            transform.position = trayTargetPosition;
            transform.localScale = trayTargetScale;
            if (rb2d != null)
            {
                rb2d.position = trayTargetPosition;
            }

            State = BlockState.InTray;
            activeRoutine = null;
            onArrived?.Invoke(this);
        }

        private IEnumerator SlideInTrayRoutine()
        {
            while (Vector3.Distance(transform.position, trayTargetPosition) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, trayTargetPosition, trayGlideSpeed * Time.deltaTime);
                yield return null;
            }

            transform.position = trayTargetPosition;
            if (rb2d != null)
            {
                rb2d.position = trayTargetPosition;
            }
            activeRoutine = null;
        }

        public void PlayMatchPop(Action<NumberBlock> onComplete)
        {
            StopAllActiveCoroutines();
            State = BlockState.Matching;
            activeRoutine = StartCoroutine(MatchPopCoroutine(onComplete));
        }

        private IEnumerator MatchPopCoroutine(Action<NumberBlock> onComplete)
        {
            Vector3 baseScale = transform.localScale;
            Vector3 peakScale = baseScale * 1.24f;

            float growTime = 0.09f;
            float elapsed = 0f;
            while (elapsed < growTime)
            {
                elapsed += Time.deltaTime;
                transform.localScale = Vector3.Lerp(baseScale, peakScale, Mathf.Clamp01(elapsed / growTime));
                yield return null;
            }

            float shrinkTime = 0.14f;
            elapsed = 0f;
            while (elapsed < shrinkTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / shrinkTime);
                transform.localScale = Vector3.Lerp(peakScale, Vector3.zero, t * t);
                yield return null;
            }

            transform.localScale = Vector3.zero;
            activeRoutine = null;
            onComplete?.Invoke(this);
        }

        private IEnumerator MoveKinematicRoutine(Vector2 from, Vector2 to, float speed)
        {
            float distance = Vector2.Distance(from, to);
            if (distance < 0.001f)
            {
                yield break;
            }

            float duration = distance / Mathf.Max(0.1f, speed);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                yield return new WaitForFixedUpdate();
                elapsed += Time.fixedDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                Vector2 nextPos = Vector2.Lerp(from, to, t);
                if (rb2d != null)
                {
                    rb2d.MovePosition(nextPos);
                }
                else
                {
                    transform.position = nextPos;
                }
            }

            if (rb2d != null)
            {
                rb2d.MovePosition(to);
            }
            transform.position = to;
        }

        private void StopAllActiveCoroutines()
        {
            if (activeRoutine != null)
            {
                StopCoroutine(activeRoutine);
                activeRoutine = null;
            }
            if (recoilRoutine != null)
            {
                StopCoroutine(recoilRoutine);
                recoilRoutine = null;
            }
        }

        public void OnRentFromPool()
        {
            ConfigurePhysics();
            State = BlockState.OnBoard;
            if (boxCollider != null)
            {
                boxCollider.enabled = true;
            }
            if (arrowRenderer != null)
            {
                arrowRenderer.gameObject.SetActive(true);
            }
        }

        public void OnReturnToPool()
        {
            StopAllActiveCoroutines();
            State = BlockState.OnBoard;
            if (boxCollider != null)
            {
                boxCollider.enabled = false;
            }
            if (rb2d != null)
            {
                rb2d.linearVelocity = Vector2.zero;
            }
        }
    }
}
