# Tasks: AR Furniture V1

- [x] **Task 1: Buat `FurnitureItemData.cs`**
  - Acceptance: Class serializable memuat `itemName`, `dimensions`, `material`, `description`, `prefab`, dan `defaultScale`.
  - Verify: Review kode C# sesuai konvensi `SPEC.md`.
  - Files: `Assets/Scripts/FurnitureItemData.cs`

- [x] **Task 2: Buat `ARSimpleUIController.cs` (termasuk Panel Information)**
  - Acceptance: Menyediakan kontrol tombol Meja, Kursi, Lemari, Reset, update teks status UI, serta `ShowInformation(FurnitureItemData)` dan `HideInformation()` untuk Panel Information.
  - Verify: Review koneksi event UI dan null-safety pada komponen `TMP_Text` / `GameObject` panel.
  - Files: `Assets/Scripts/ARSimpleUIController.cs`

- [x] **Task 3: Buat `ARObjectManipulator.cs`**
  - Acceptance: Mendukung interaksi Tap (select + buka Panel Information), 1-finger drag (Move di atas plane), dan 2-finger pinch/twist (Scale dengan clamp min/max & Rotate sumbu Y).
  - Verify: Review null-safety, batas scale, dan kompatibilitas `Input.GetTouch` (Active Input Handling: Both).
  - Files: `Assets/Scripts/ARObjectManipulator.cs`

- [x] **Task 4: Buat `ARFurnitureManager.cs`**
  - Acceptance: Mendukung pemilihan indeks furnitur, pengecekan UI raycast block, `ARRaycastManager.Raycast` ke plane, `ARAnchorManager.TryAddAnchorAsync` (AR Foundation 6), spawn prefab beserta data informasinya, dan `ResetAllObjects()`.
  - Verify: Review API AR Foundation 6 (`TryAddAnchorAsync`, `TrackableType.PlaneWithinPolygon`).
  - Files: `Assets/Scripts/ARFurnitureManager.cs`

- [x] **Task 5: Buat `docs/UNITY_SETUP_GUIDE.md`**
  - Acceptance: Panduan lengkap setup Unity 6 (Package Manager, Player Settings Android, `XROrigin`, `ARSession`, Prefab + `BoxCollider`, UI Canvas + Panel Information, dan langkah Build APK).
  - Verify: Checklist mencakup seluruh syarat di `SPEC.md`.
  - Files: `docs/UNITY_SETUP_GUIDE.md`
