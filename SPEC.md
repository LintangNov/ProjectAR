# Spec: Aplikasi AR Furniture (Meja, Kursi, Lemari) — V1

## Objective
Membangun aplikasi Augmented Reality berbasis Android untuk menempatkan dan berinteraksi dengan 3 model furnitur (**Meja**, **Kursi**, dan **Lemari**) secara *real-time* pada permukaan dunia nyata (lantai/meja).

Karena pengembangan kode dilakukan terpisah dari Unity Editor, seluruh logika ditulis dalam script **C#** yang bersih dan modular di repositori ini, disertai **panduan setup Unity Editor** agar anggota tim yang memegang Unity 6 dapat langsung memasang script ke *Scene*, melakukan *Inspector wiring*, dan melakukan *Build APK*.

## Tech Stack
- **Engine:** Unity 6 (6000.x)
- **AR Framework:** AR Foundation 6.x + Google ARCore XR Plugin
- **Target Platform:** Android (Minimum API Level 24 / Android 7.0+, IL2CPP, ARM64, OpenGLES3)
- **Language:** C# (.cs)
- **Input Handling:** Legacy `Input` / `Both` (`Input.GetTouch`) agar kompatibel langsung tanpa konfigurasi *Input Action Asset* tambahan
- **UI:** Unity UI (`UnityEngine.UI` + `TextMeshPro` jika diperlukan)

## Commands
Pengembangan script dan penyusunan Scene dilakukan di Unity 6 Editor oleh pengembang utama, sedangkan *Build APK* dapat dilakukan di perangkat rekan tim:
```text
Compile Check : Buka project di Unity 6 Editor → periksa Console (0 error merah)
Editor Test   : Window → XR → AR Foundation → XR Simulation (opsional untuk preview cepat)
Build APK     : File → Build Profiles → Android → Build And Run
Logcat Debug  : adb logcat -s Unity ARCore
```

## Project Structure
```text
projectAR/
├── SPEC.md                          # Spesifikasi proyek (source of truth)
├── Assets/
│   └── Scripts/                     # Seluruh script C# siap pakai untuk Unity
│       ├── FurnitureItemData.cs     # Data item furnitur (nama, dimensi, material, deskripsi, prefab, skala)
│       ├── ARFurnitureManager.cs    # AR Plane Detection, Raycast, Anchor, & Spawn objek
│       ├── ARObjectManipulator.cs   # Interaksi Tap (pilih + tampilkan info), Move (drag), Rotate, & Scale
│       └── ARSimpleUIController.cs  # Pemilihan furnitur, Panel Information, & Reset
└── docs/
    └── UNITY_SETUP_GUIDE.md         # Panduan langkah-demi-langkah untuk teman di Unity 6
```

## Code Style
Mengikuti konvensi standar C# Unity: `PascalCase` untuk class, method publik, dan property; `_camelCase` untuk field private; `[SerializeField]` untuk field yang di-assign di Inspector agar tetap terenkapsulasi.

```csharp
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARFurniture
{
    public class ExampleARHandler : MonoBehaviour
    {
        [Header("AR References")]
        [SerializeField] private ARRaycastManager _raycastManager;

        private bool TryGetPlaneHit(Vector2 screenPosition, out Pose hitPose)
        {
            hitPose = default;
            if (_raycastManager == null) return false;
            return true;
        }
    }
}
```

## Testing Strategy
Karena tidak ada Unity Test Runner di mesin penulis kode, verifikasi dilakukan dalam 2 lapis:
1. **Static & Code Review:** Memastikan seluruh API sesuai Unity 6 / AR Foundation 6 (`XROrigin`, `ARRaycastManager`, `ARPlaneManager`, `ARAnchorManager`), null-safe, dan bebas *syntax error*.
2. **Device & Functional Testing (oleh pemegang Unity 6 di HP Android ARCore):**
   - Kamera AR terbuka dan menampilkan feed kamera nyata.
   - `ARPlaneManager` mendeteksi bidang horizontal (lantai/meja).
   - Tap pada plane memunculkan furnitur yang dipilih (Meja / Kursi / Lemari) dengan `ARAnchor`.
   - Gestur 1 jari menggeser (*Move*) objek di atas plane.
   - Gestur 2 jari memutar (*Rotate*) dan memperbesar/memperkecil (*Scale*) objek dengan batas min/max yang aman.
   - Tombol Reset menghapus objek yang sudah ditempatkan.

## Boundaries
- **Always:**
  - Gunakan bahasa C# (`.cs`), bukan C++.
  - Gunakan API AR Foundation 6 (`Unity.XR.CoreUtils.XROrigin`, bukan `ARSessionOrigin` yang sudah deprecated).
  - Sertakan validasi `null` dan batas minimum/maksimum pada *Scale* agar objek tidak hilang atau terlalu besar.
  - Abaikan sentuhan jari jika mengenai UI Canvas (`EventSystem.current.IsPointerOverGameObject`) agar klik tombol UI tidak ikut men-spawn objek di belakangnya.
- **Ask First:**
  - Menambah dependency package eksternal di luar `AR Foundation`, `ARCore XR Plugin`, dan `UGUI/TextMeshPro`.
  - Mengubah *Active Input Handling* menjadi hanya *New Input System* (karena mengubah cara baca `Touch`).
- **Never:**
  - Membuat atau mengedit file `.unity` (Scene), `.prefab`, atau `.meta` secara manual dari teks.
  - Menggunakan library/API Unity versi lama yang sudah dihapus di Unity 6.

## Success Criteria
- Seluruh script C# terkompilasi tanpa error di Unity 6 Editor milik teman.
- Aplikasi berhasil di-build menjadi APK Android dan berjalan di HP Android yang mendukung ARCore.
- Pengguna dapat memilih salah satu dari 3 furnitur (**Meja**, **Kursi**, **Lemari**), mendeteksi bidang datar (*Plane Detection*), meletakkan objek (*Raycast + Anchor*), serta melakukan interaksi **Tap** (memilih objek & membuka **Panel Information**), **Move (geser)**, **Rotate (putar)**, dan **Scale (perbesar/perkecil)**.
- **Panel Information** menampilkan informasi relevan dari objek yang dipilih (nama, dimensi, material, dan deskripsi) serta dapat ditutup.
- Panduan setup (`docs/UNITY_SETUP_GUIDE.md`) cukup jelas untuk diikuti anggota tim tanpa kebingungan.

## Out of Scope (Deferred to V2)
- Halaman navigasi tambahan (**Home**, **Instruction**, **Exit**) — ditunda ke V2 agar V1 fokus pada AR View, Interaksi, dan Panel Information.
- **Performance Monitor** (pengukuran FPS, *loading time*, *response time*, *memory usage* untuk BAB 5/Evaluasi) — ditunda ke V2.
- Fitur pengayaan (Database online, Occlusion, Multi-object, AI/YOLO, GIS) — di luar cakupan V1.

## Open Questions
- Semua pertanyaan terbuka V1 telah terjawab: *Active Input Handling* diset ke **Both**, cakupan V1 fokus pada fitur inti AR + interaksi, dan pengguna sudah memasang Unity 6 Editor. (Status: **Approved**)
