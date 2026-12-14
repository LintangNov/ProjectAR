# Panduan Setup Unity 6 — AR Furniture (Meja, Kursi, Lemari)

Panduan ini disusun untuk menyiapkan Scene, Prefab, UI, dan Build APK Android di **Unity 6** menggunakan 4 script C# yang ada di `Assets/Scripts/`.

---

## 1. Install Package yang Dibutuhkan
Buka **Window → Package Manager**, ganti filter ke **Unity Registry**, lalu install:
1. **AR Foundation** (versi 6.x)
2. **Google ARCore XR Plugin**

*(Pastikan juga modul **Android Build Support** + SDK/NDK/JDK sudah terpasang di Unity Hub untuk proses Build APK).*

---

## 2. Pengaturan Project Settings (Android)
Buka **Edit → Project Settings**:

1. **XR Plug-in Management** → pilih tab **Android** (ikon robot) → centang **Google ARCore**.
2. **Player** → tab **Android** → **Other Settings**:
   - **Graphics APIs:** Hapus **Vulkan** (klik `-`), sisakan **OpenGLES3** (mencegah layar kamera hitam di beberapa HP).
   - **Minimum API Level:** **Android 7.0 'Nougat' (API level 24)** atau lebih tinggi.
   - **Scripting Backend:** **IL2CPP**.
   - **Target Architectures:** Centang **ARM64**.
   - **Active Input Handling** (di bagian *Configuration* di dalam *Other Settings*): ubah menjadi **Both** agar `Input.GetTouch` pada script AR berjalan tanpa error. *(Jika muncul pop-up konfirmasi restart Unity Editor, klik **Apply** / **Restart**).*

---

## 3. Menyiapkan Prefab 3D (Meja, Kursi, Lemari)
1. Masukkan file model 3D (`.fbx` / `.obj`) ke folder `Assets/Models/`.
2. Tarik masing-masing model ke Scene untuk mengecek ukuran & posisi alas:
   - Pastikan bagian bawah furnitur menempel di `Y = 0`. *(Tips: jika titik tengah model melayang/tenggelam, buat Empty GameObject bernama `MejaPrefab`, taruh model sebagai child-nya, lalu geser posisi `Y` child hingga alasnya pas di `Y = 0`).*
3. Tambahkan komponen **`Box Collider`** pada root Prefab furnitur dan sesuaikan ukurannya membungkus model. **(Wajib, agar interaksi Tap bisa mendeteksi objek!)**
4. Tarik objek dari Hierarchy ke folder `Assets/Prefabs/` untuk menjadikannya Prefab, lalu hapus dari Hierarchy.

---

## 4. Menyusun Scene Hierarchy (Unity 6)
1. Hapus `Main Camera` bawaan dari Hierarchy.
2. Tambahkan **AR Session**: Klik kanan di Hierarchy → **XR → AR Session**.
3. Tambahkan **XR Origin**: Klik kanan di Hierarchy → **XR → XR Origin (Mobile AR)**.
4. Klik **XR Origin** di Hierarchy, lalu di Inspector pastikan terpasang komponen berikut (*Add Component* jika belum ada):
   - **`AR Plane Manager`**
     - *Detection Mode:* centang **Horizontal** saja.
     - *Plane Prefab:* klik kanan di Hierarchy → **XR → AR Default Plane**, tarik ke `Assets/Prefabs/` menjadi prefab, lalu masukkan prefab tersebut ke slot *Plane Prefab* (agar lantai yang terdeteksi terlihat).
   - **`AR Raycast Manager`**
   - **`AR Anchor Manager`**
5. Buat Empty GameObject baru bernama **`ARManager`**, lalu pasang script **`ARFurnitureManager`**.

---

## 5. Menyusun UI Canvas & Panel Information
1. Klik kanan di Hierarchy → **UI → Canvas** (pastikan `EventSystem` ikut terbuat otomatis).
2. Di `Canvas`, atur komponen `Canvas Scaler` → *UI Scale Mode* menjadi **Scale With Screen Size** (misal `1080 x 1920`).
3. Buat elemen UI di dalam `Canvas`:
   - **StatusText** (`UI → Text - TextMeshPro`) di bagian atas layar.
   - **BottomPanel** di bagian bawah layar berisi 4 `Button - TextMeshPro`:
     - `BtnMeja` (teks: "Meja")
     - `BtnKursi` (teks: "Kursi")
     - `BtnLemari` (teks: "Lemari")
     - `BtnReset` (teks: "Reset")
   - **InfoPanel** (`UI → Panel`) di bagian tengah/samping layar, berisi:
     - `InfoTitleText` (`TMP_Text`)
     - `InfoDimensionsText` (`TMP_Text`)
     - `InfoMaterialText` (`TMP_Text`)
     - `InfoDescriptionText` (`TMP_Text`)
     - `BtnCloseInfo` (`Button - TextMeshPro`, teks: "Tutup")
4. Pasang script **`ARSimpleUIController`** pada `Canvas`.

---

## 6. Inspector Wiring (Menghubungkan Referensi)

### A. Pada `ARManager` (`ARFurnitureManager`)
- `_raycastManager` → tarik **XR Origin**
- `_anchorManager` → tarik **XR Origin**
- `_arCamera` → tarik **Main Camera** (ada di dalam `XR Origin → Camera Offset`)
- `_uiController` → tarik **Canvas**
- `_furnitureItems` → isi Size = `3`:
  - **Element 0:** `Item Name` = `Meja`, isi `Dimensions`, `Material`, `Description`, masukkan `MejaPrefab`, `Default Scale` = `1` (sesuaikan jika terlalu besar/kecil)
  - **Element 1:** `Item Name` = `Kursi`, isi detail & masukkan `KursiPrefab`
  - **Element 2:** `Item Name` = `Lemari`, isi detail & masukkan `LemariPrefab`

### B. Pada `Canvas` (`ARSimpleUIController`)
- `_furnitureManager` → tarik **ARManager**
- `_statusText` → tarik **StatusText**
- `_infoPanel` → tarik **InfoPanel**
- `_infoTitleText`, `_infoDimensionsText`, `_infoMaterialText`, `_infoDescriptionText` → tarik masing-masing `TMP_Text` di dalam `InfoPanel`

### C. Menghubungkan Tombol (`On Click ()`)
- **`BtnMeja`:** tarik `Canvas` → pilih `ARSimpleUIController.OnSelectFurnitureButton(int)` → isi `0`
- **`BtnKursi`:** tarik `Canvas` → pilih `ARSimpleUIController.OnSelectFurnitureButton(int)` → isi `1`
- **`BtnLemari`:** tarik `Canvas` → pilih `ARSimpleUIController.OnSelectFurnitureButton(int)` → isi `2`
- **`BtnReset`:** tarik `Canvas` → pilih `ARSimpleUIController.OnResetButton()`
- **`BtnCloseInfo`:** tarik `Canvas` → pilih `ARSimpleUIController.HideInformation()`

---

## 7. Build APK Android (untuk Rekan Tim)
1. Buka **File → Build Profiles** → pilih **Android** → klik **Switch Platform** (jika belum).
2. Pastikan Scene saat ini sudah masuk di daftar *Scene List* (**Add Open Scenes**).
3. Sambungkan HP Android yang mendukung **ARCore** (pastikan *Developer Options* & *USB Debugging* aktif).
4. Klik **Build And Run** (atau **Build** untuk menyimpan file `.apk`).

---

## 8. Checklist Pengujian di HP Android
- [ ] Kamera terbuka dan meminta izin kamera.
- [ ] Menggerakkan HP ke lantai memunculkan visual *Plane Detection*.
- [ ] Menekan tombol **Meja / Kursi / Lemari** lalu tap lantai memunculkan objek sesuai pilihan.
- [ ] **Tap** pada objek yang sudah diletakkan membuka **Panel Information** dengan data yang benar.
- [ ] **Geser 1 jari** memindahkan posisi objek di atas lantai.
- [ ] **Putar 2 jari** merotasi objek, **cubit 2 jari** memperbesar/memperkecil objek.
- [ ] Tombol **Reset** menghapus seluruh objek dan menutup Panel Information.
