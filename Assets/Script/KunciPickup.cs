using UnityEngine;
using UnityEngine.UI;

public class KunciPickup : MonoBehaviour
{
    public GameObject intText;
    public string namaKunciIni; // Isi di Inspector, misal: "Kunci_Pintu2"

    private Text textKomponen;

    void Start()
    {
        if (intText != null)
        {
            textKomponen = intText.GetComponent<Text>();
        }
    }

    public void UpdateTextUI()
    {
        if (textKomponen != null)
        {
            textKomponen.text = "Ambil " + namaKunciIni + " (E)";
        }
    }

    // Dipanggil oleh DetectorInteraksi saat player menekan E pada kunci
    public void AmbilKunci(PlayerInventory inventory)
    {
        if (inventory != null)
        {
            inventory.TambahKunci(namaKunciIni); // Masukkan ke kantong player
        }

        if (intText != null)
        {
            intText.SetActive(false);
        }

        Destroy(gameObject); // Hancurkan kunci di lantai
    }
}