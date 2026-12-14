# Implementation Plan: AR Furniture V1 (Unity 6)

## 1. Architecture & Components
Seluruh logika dibagi menjadi 4 script C# di `Assets/Scripts/` dengan tanggung jawab tunggal (*single responsibility*):

1. **`FurnitureItemData.cs`** (`[System.Serializable]` class)
   - Menyimpan metadata tiap item furnitur: `itemName` (Meja/Kursi/Lemari), `dimensions`, `material`, `description`, `prefab` (`GameObject`), `defaultScale` (`float`).
2. **`ARFurnitureManager.cs`** (`MonoBehaviour`)
   - Bergantung pada: `ARRaycastManager`, `ARAnchorManager`, `ARPlaneManager`, `ARSimpleUIController`, dan `FurnitureItemData[]`.
   - Menangani deteksi sentuhan pada area non-UI (`EventSystem.current.IsPointerOverGameObject`), melakukan `ARRaycastManager.Raycast` ke `TrackableType.PlaneWithinPolygon`, membuat anchor secara asinkron menggunakan **`ARAnchorManager.TryAddAnchorAsync(hitPose)`** (standar AR Foundation 6), lalu meng-instantiate prefab furnitur sebagai child dari anchor tersebut dan menyematkan data `FurnitureItemData`-nya.
   - Menyediakan method `SelectFurniture(int index)` dan `ResetAllObjects()`.
3. **`ARObjectManipulator.cs`** (`MonoBehaviour` — otomatis dipasang/diinisialisasi pada setiap objek furnitur)
   - Menyimpan referensi `FurnitureItemData` milik objek tersebut.
   - **Tap:** Menggunakan `Physics.Raycast` dari `Camera.main` untuk memilih objek furnitur yang disentuh dan memicu `ARSimpleUIController.ShowInformation(itemData)` agar **Panel Information** tampil.
   - **Move (1 jari):** Saat 1 jari digeser pada objek terpilih, melakukan `ARRaycastManager.Raycast` ke plane dan memindahkan posisi objek secara halus mengikuti bidang datar.
   - **Rotate & Scale (2 jari):** Saat 2 jari aktif (*pinch & twist*), menghitung perubahan jarak antar jari untuk mengubah `localScale` (dibatasi `minScale`–`maxScale`) dan perubahan delta horizontal untuk memutar `transform.Rotate` pada sumbu Y.
4. **`ARSimpleUIController.cs`** (`MonoBehaviour`)
   - Menghubungkan tombol UI Unity (`Button` Meja, Kursi, Lemari, Reset, dan tombol Tutup Info) ke `ARFurnitureManager`.
   - Mengelola **Panel Information** (menampilkan Nama, Dimensi, Material, Deskripsi objek yang dipilih, serta menyembunyikan panel saat tombol Tutup/Reset ditekan).
   - Menampilkan teks status singkat (mis. *"Arahkan kamera ke lantai lalu tap untuk meletakkan [Nama]"*).

## 2. Implementation Order (Dependency Order)
1. `FurnitureItemData.cs` (tidak punya dependensi ke script lain).
2. `ARObjectManipulator.cs` (hanya butuh `ARRaycastManager` opsional untuk drag di atas plane).
3. `ARFurnitureManager.cs` (menggunakan `FurnitureItemData` dan menginisialisasi `ARObjectManipulator` pada objek yang di-spawn).
4. `ARSimpleUIController.cs` (mengontrol `ARFurnitureManager`).
5. `docs/UNITY_SETUP_GUIDE.md` (panduan lengkap setup Unity 6 Editor, impor model 3D, pemasangan Collider, Hierarchy `XROrigin`, dan Build Settings Android untuk dikirim ke teman).

## 3. Risks & Mitigations
- **Sentuhan tombol UI ikut men-spawn objek:** Mitigasi dengan mengecek `EventSystem.current.IsPointerOverGameObject(touch.fingerId)` sebelum melakukan raycast penempatan.
- **Model 3D tidak bisa di-tap:** Mitigasi dengan memastikan setiap prefab memiliki `Collider` (`BoxCollider`) dan didokumentasikan jelas di `UNITY_SETUP_GUIDE.md`.
- **Perbedaan skala asli model 3D dari internet:** Mitigasi dengan `defaultScale` di `FurnitureItemData` dan batas `minScale`/`maxScale` di `ARObjectManipulator`.

## 4. Verification Checkpoints
- **Checkpoint 1:** Semua 4 file `.cs` bebas *syntax error* dan memakai API Unity 6 / AR Foundation 6 yang valid.
- **Checkpoint 2:** Saat dimasukkan ke Unity 6 Editor oleh kamu, Console menunjukkan **0 Error**.
- **Checkpoint 3:** Setelah di-build APK oleh temanmu dan dijalankan di HP Android ARCore, seluruh skenario *Plane Detection → Tap → Move → Rotate → Scale → Reset* berjalan sesuai kriteria sukses di `SPEC.md`.
