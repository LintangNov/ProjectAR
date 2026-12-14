using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARFurniture
{
    /// <summary>
    /// Menangani interaksi Move (1 jari geser di atas plane), Rotate (2 jari putar),
    /// dan Scale (2 jari cubit) pada objek furnitur yang sedang dipilih.
    /// </summary>
    public class ARObjectManipulator : MonoBehaviour
    {
        [Header("Scale Settings")]
        [SerializeField] private float _minScaleMultiplier = 0.25f;
        [SerializeField] private float _maxScaleMultiplier = 3.0f;

        [Header("Rotation & Move Settings")]
        [SerializeField] private float _rotateSensitivity = 1.0f;
        [SerializeField] private float _moveSmoothSpeed = 15f;

        public FurnitureItemData ItemData { get; private set; }

        private ARRaycastManager _raycastManager;
        private Vector3 _initialScale;
        private bool _isSelected;
        private static readonly List<ARRaycastHit> _hits = new List<ARRaycastHit>();

        public void Initialize(FurnitureItemData data, ARRaycastManager raycastManager)
        {
            ItemData = data;
            _raycastManager = raycastManager;
            _initialScale = transform.localScale;
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
        }

        private void Update()
        {
            if (!_isSelected || Input.touchCount == 0) return;

            if (Input.touchCount == 1)
            {
                HandleOneFingerMove(Input.GetTouch(0));
            }
            else if (Input.touchCount == 2)
            {
                HandleTwoFingerRotateAndScale(Input.GetTouch(0), Input.GetTouch(1));
            }
        }

        private void HandleOneFingerMove(Touch touch)
        {
            if (touch.phase != TouchPhase.Moved || _raycastManager == null) return;
            if (IsPointerOverUI(touch.fingerId)) return;

            if (_raycastManager.Raycast(touch.position, _hits, TrackableType.PlaneWithinPolygon))
            {
                Vector3 targetPos = _hits[0].pose.position;
                transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * _moveSmoothSpeed);
            }
        }

        private void HandleTwoFingerRotateAndScale(Touch touch0, Touch touch1)
        {
            if (IsPointerOverUI(touch0.fingerId) || IsPointerOverUI(touch1.fingerId)) return;
            if (touch0.phase != TouchPhase.Moved && touch1.phase != TouchPhase.Moved) return;

            Vector2 prevPos0 = touch0.position - touch0.deltaPosition;
            Vector2 prevPos1 = touch1.position - touch1.deltaPosition;

            // Scale (pinch-to-zoom)
            float prevDistance = Vector2.Distance(prevPos0, prevPos1);
            float currDistance = Vector2.Distance(touch0.position, touch1.position);
            if (prevDistance > 0.01f)
            {
                float scaleFactor = currDistance / prevDistance;
                float targetX = transform.localScale.x * scaleFactor;
                float minS = _initialScale.x * _minScaleMultiplier;
                float maxS = _initialScale.x * _maxScaleMultiplier;
                float clampedX = Mathf.Clamp(targetX, minS, maxS);
                float ratio = clampedX / Mathf.Max(0.0001f, _initialScale.x);
                transform.localScale = _initialScale * ratio;
            }

            // Rotate (two-finger twist around Y axis)
            Vector2 prevDir = prevPos1 - prevPos0;
            Vector2 currDir = touch1.position - touch0.position;
            if (prevDir.sqrMagnitude > 0.01f && currDir.sqrMagnitude > 0.01f)
            {
                float angleDelta = Vector2.SignedAngle(prevDir, currDir);
                transform.Rotate(Vector3.up, -angleDelta * _rotateSensitivity, Space.World);
            }
        }

        private static bool IsPointerOverUI(int fingerId)
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(fingerId);
        }
    }
}
