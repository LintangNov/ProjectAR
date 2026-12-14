using UnityEngine;

namespace ARFurniture
{
    /// <summary>
    /// Menyimpan data metadata dan prefab untuk satu item furnitur.
    /// </summary>
    [System.Serializable]
    public class FurnitureItemData
    {
        [Tooltip("Nama furnitur yang tampil di UI (misal: Meja, Kursi, Lemari)")]
        public string itemName = "Furnitur";

        [Tooltip("Dimensi fisik objek (misal: 120 x 60 x 75 cm)")]
        public string dimensions = "100 x 100 x 100 cm";

        [Tooltip("Material utama furnitur (misal: Kayu Jati)")]
        public string material = "Kayu";

        [TextArea(2, 5)]
        [Tooltip("Deskripsi singkat mengenai fungsi atau detail furnitur")]
        public string description = "Deskripsi furnitur.";

        [Tooltip("Prefab 3D model furnitur (wajib memiliki Collider agar bisa di-Tap)")]
        public GameObject prefab;

        [Tooltip("Skala awal saat objek pertama kali diletakkan di bidang AR")]
        public float defaultScale = 1.0f;
    }
}
