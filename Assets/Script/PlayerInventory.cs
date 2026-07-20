using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    // Daftar nama kunci yang dimiliki player
    private List<string> daftarKunci = new List<string>();

    // Fungsi untuk menambah kunci ke kantong
    public void TambahKunci(string namaKunci)
    {
        if (!daftarKunci.Contains(namaKunci))
        {
            daftarKunci.Add(namaKunci);
            Debug.Log("Mengambil kunci: " + namaKunci);
        }
    }

    // Fungsi untuk mengecek apakah player punya kunci tertentu
    public bool PunyaKunci(string namaKunci)
    {
        return daftarKunci.Contains(namaKunci);
    }
}