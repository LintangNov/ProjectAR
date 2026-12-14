using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARFurniture
{
    /// <summary>
    /// Mengelola Plane Detection, Raycast, pembuatan ARAnchor (AR Foundation 6),
    /// penempatan 3 objek furnitur, serta seleksi objek via Tap.
    /// </summary>
    public class ARFurnitureManager : MonoBehaviour
    {
        [Header("AR Foundation 6 References")]
        [SerializeField] private ARRaycastManager _raycastManager;
        [SerializeField] private ARAnchorManager _anchorManager;
        [SerializeField] private Camera _arCamera;

        [Header("UI Reference")]
        [SerializeField] private ARSimpleUIController _uiController;

        [Header("Furniture Catalog (Meja, Kursi, Lemari)")]
        [SerializeField] private FurnitureItemData[] _furnitureItems;

        private int _selectedIndex = 0;
        private ARObjectManipulator _selectedObject;
        private readonly List<ARAnchor> _spawnedAnchors = new List<ARAnchor>();
        private static readonly List<ARRaycastHit> _hits = new List<ARRaycastHit>();

        private void Awake()
        {
            if (_arCamera == null)
            {
                _arCamera = Camera.main;
            }
        }

        private void Update()
        {
            if (Input.touchCount != 1) return;

            Touch touch = Input.GetTouch(0);
            if (touch.phase != TouchPhase.Began) return;

            // Abaikan sentuhan jika mengenai UI Canvas (tombol / Panel Information)
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            {
                return;
            }

            // 1. Cek apakah user men-Tap objek furnitur yang sudah ada
            if (TrySelectExistingObject(touch.position))
            {
                return;
            }

            // 2. Jika tidak mengenai objek, lakukan AR Raycast ke bidang datar (Plane)
            TryPlaceFurniture(touch.position);
        }

        public void SelectFurniture(int index)
        {
            if (_furnitureItems == null || index < 0 || index >= _furnitureItems.Length) return;
            _selectedIndex = index;
        }

        public string GetSelectedFurnitureName()
        {
            if (_furnitureItems == null || _furnitureItems.Length == 0) return "Furnitur";
            return _furnitureItems[_selectedIndex].itemName;
        }

        public void ResetAllObjects()
        {
            foreach (ARAnchor anchor in _spawnedAnchors)
            {
                if (anchor != null)
                {
                    Destroy(anchor.gameObject);
                }
            }

            _spawnedAnchors.Clear();
            _selectedObject = null;
        }

        private bool TrySelectExistingObject(Vector2 screenPosition)
        {
            if (_arCamera == null) return false;

            Ray ray = _arCamera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit hitInfo))
            {
                ARObjectManipulator manipulator = hitInfo.collider.GetComponentInParent<ARObjectManipulator>();
                if (manipulator != null)
                {
                    SetActiveObject(manipulator);
                    if (_uiController != null)
                    {
                        _uiController.ShowInformation(manipulator.ItemData);
                        _uiController.UpdateStatus($"Terpilih: {manipulator.ItemData.itemName}. Geser 1 jari / putar & skala 2 jari.");
                    }
                    return true;
                }
            }

            return false;
        }

        private void TryPlaceFurniture(Vector2 screenPosition)
        {
            if (_raycastManager == null || _anchorManager == null) return;
            if (_furnitureItems == null || _furnitureItems.Length == 0) return;

            FurnitureItemData item = _furnitureItems[_selectedIndex];
            if (item == null || item.prefab == null)
            {
                Debug.LogWarning($"[ARFurnitureManager] Prefab untuk index {_selectedIndex} belum diisi di Inspector.");
                return;
            }

            if (_raycastManager.Raycast(screenPosition, _hits, TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = _hits[0].pose;
                PlaceFurnitureAtPoseAsync(hitPose, item);
            }
        }

        private async void PlaceFurnitureAtPoseAsync(Pose hitPose, FurnitureItemData item)
        {
            try
            {
                var result = await _anchorManager.TryAddAnchorAsync(hitPose);
                if (this == null) return;

                if (result.status.IsSuccess() && result.value != null)
                {
                    ARAnchor anchor = result.value;
                    _spawnedAnchors.Add(anchor);

                    GameObject instance = Instantiate(item.prefab, anchor.transform.position, anchor.transform.rotation, anchor.transform);
                    instance.transform.localScale = Vector3.one * item.defaultScale;

                    ARObjectManipulator manipulator = instance.GetComponent<ARObjectManipulator>();
                    if (manipulator == null)
                    {
                        manipulator = instance.AddComponent<ARObjectManipulator>();
                    }

                    manipulator.Initialize(item, _raycastManager);
                    SetActiveObject(manipulator);

                    if (_uiController != null)
                    {
                        _uiController.UpdateStatus($"{item.itemName} diletakkan! Tap objek untuk lihat info.");
                    }
                }
                else
                {
                    Debug.LogWarning($"[ARFurnitureManager] Gagal membuat ARAnchor: {result.status}");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ARFurnitureManager] Error saat membuat anchor: {ex.Message}");
            }
        }

        private void SetActiveObject(ARObjectManipulator newSelection)
        {
            if (_selectedObject != null)
            {
                _selectedObject.SetSelected(false);
            }

            _selectedObject = newSelection;
            if (_selectedObject != null)
            {
                _selectedObject.SetSelected(true);
            }
        }
    }
}
