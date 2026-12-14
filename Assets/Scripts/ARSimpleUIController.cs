using TMPro;
using UnityEngine;

namespace ARFurniture
{
    /// <summary>
    /// Mengelola tombol pemilihan furnitur, teks status AR, dan Panel Information.
    /// </summary>
    public class ARSimpleUIController : MonoBehaviour
    {
        [Header("Core Reference")]
        [SerializeField] private ARFurnitureManager _furnitureManager;

        [Header("Status UI")]
        [SerializeField] private TMP_Text _statusText;

        [Header("Information Panel UI")]
        [SerializeField] private GameObject _infoPanel;
        [SerializeField] private TMP_Text _infoTitleText;
        [SerializeField] private TMP_Text _infoDimensionsText;
        [SerializeField] private TMP_Text _infoMaterialText;
        [SerializeField] private TMP_Text _infoDescriptionText;

        private void Start()
        {
            HideInformation();
            UpdateStatus("Arahkan kamera ke lantai lalu tap untuk meletakkan furnitur.");
        }

        /// <summary>
        /// Dipanggil oleh tombol UI (Meja = 0, Kursi = 1, Lemari = 2).
        /// </summary>
        public void OnSelectFurnitureButton(int index)
        {
            if (_furnitureManager == null) return;

            _furnitureManager.SelectFurniture(index);
            string selectedName = _furnitureManager.GetSelectedFurnitureName();
            UpdateStatus($"Dipilih: {selectedName}. Tap bidang datar untuk meletakkan.");
        }

        /// <summary>
        /// Dipanggil oleh tombol Reset untuk menghapus seluruh objek AR.
        /// </summary>
        public void OnResetButton()
        {
            if (_furnitureManager == null) return;

            _furnitureManager.ResetAllObjects();
            HideInformation();
            UpdateStatus("Semua objek dihapus. Tap bidang datar untuk meletakkan lagi.");
        }

        /// <summary>
        /// Menampilkan Panel Information berdasarkan data furnitur yang di-Tap.
        /// </summary>
        public void ShowInformation(FurnitureItemData data)
        {
            if (data == null || _infoPanel == null) return;

            if (_infoTitleText != null)
                _infoTitleText.text = data.itemName;

            if (_infoDimensionsText != null)
                _infoDimensionsText.text = $"Dimensi: {data.dimensions}";

            if (_infoMaterialText != null)
                _infoMaterialText.text = $"Material: {data.material}";

            if (_infoDescriptionText != null)
                _infoDescriptionText.text = data.description;

            _infoPanel.SetActive(true);
        }

        /// <summary>
        /// Menutup Panel Information (bisa dihubungkan ke tombol Tutup / Close).
        /// </summary>
        public void HideInformation()
        {
            if (_infoPanel != null)
            {
                _infoPanel.SetActive(false);
            }
        }

        public void UpdateStatus(string message)
        {
            if (_statusText != null)
            {
                _statusText.text = message;
            }
        }
    }
}
