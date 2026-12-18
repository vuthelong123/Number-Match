using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace NumberMatch.Gameplay
{
    public class InputController : MonoBehaviour
    {
        [SerializeField] private Camera mainCamera;

        public event Action<NumberBlock> OnBlockTapped;

        public bool InputEnabled { get; set; } = true;

        private void Awake()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
        }

        public void SetCamera(Camera cam)
        {
            mainCamera = cam;
        }

        private void Update()
        {
            if (!InputEnabled || mainCamera == null)
            {
                return;
            }

            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame)
            {
                return;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Vector2 screenPos = pointer.position.ReadValue();
            Vector3 worldPos3 = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -mainCamera.transform.position.z));
            Vector2 worldPos = new Vector2(worldPos3.x, worldPos3.y);

            Collider2D hit = Physics2D.OverlapPoint(worldPos);
            if (hit == null)
            {
                return;
            }

            NumberBlock block = hit.GetComponent<NumberBlock>();
            if (block != null)
            {
                OnBlockTapped?.Invoke(block);
            }
        }
    }
}
