using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Wajib jika UI Text bawaan Unity
// using TMPro; // Aktifkan jika menggunakan TextMeshPro

public class Pintu : MonoBehaviour
{
    [Header("UI Objects")]
    public GameObject intText;   // Teks interaksi biasa (Buka/Tutup)
    public GameObject warnText;  // Teks peringatan (Terkunci!)

    [Header("Door Visuals & Audio")]
    public GameObject door_closed;
    public GameObject door_opened;
    public AudioSource open, close;
    public AudioSource soundLocked; // Opsional: Suara gagang pintu klek-klek saat terkunci

    [Header("Sistem Kunci")]
    public bool butuhKunci = false;
    public string namaKunciYangDibutuhkan;

    private Text textInteractKomponen;
    private Text textWarnKomponen;
    // private TMP_Text textInteractKomponen; // Jika TextMeshPro
    // private TMP_Text textWarnKomponen;     // Jika TextMeshPro

    [HideInInspector]
    public bool opened = false;
    private Coroutine warnCoroutine;

    void Start()
    {
        if (intText != null) textInteractKomponen = intText.GetComponent<Text>();
        if (warnText != null) textWarnKomponen = warnText.GetComponent<Text>();
        
        // Pengecekan alternatif jika pakai TMPro:
        // if (intText != null) textInteractKomponen = intText.GetComponent<TMP_Text>();
        // if (warnText != null) textWarnKomponen = warnText.GetComponent<TMP_Text>();
    }

    public void UpdateTextUI(PlayerInventory inventory = null)
    {
        if (textInteractKomponen == null) return;

        if (opened)
        {
            textInteractKomponen.text = "Tutup (E)";
        }
        else
        {
            // Jika terkunci, teks interaksi biasa tetap menampilkan "Buka (E)" 
            // Namun nanti saat ditekan E, barulah memicu teks peringatan (Warn Text)
            textInteractKomponen.text = "Buka (E)";
        }
    }

    public void InteractPintu(PlayerInventory inventory)
    {
        if (!opened)
        {
            // JIKA PINTU TERKUNCI & PLAYER TIDAK PUNYA KUNCI
            if (butuhKunci && (inventory == null || !inventory.PunyaKunci(namaKunciYangDibutuhkan)))
            {
                if (soundLocked != null) soundLocked.Play(); // Bunyi pintu terkunci

                // Picu teks peringatan muncul di layar
                TampilkanPeringatan("Pintu Terkunci! Butuh " + namaKunciYangDibutuhkan);
                return; // Stop di sini, pintu gagal terbuka
            }

            // KONDISI BUKA PINTU (Lolos cek kunci)
            door_closed.SetActive(false);
            door_opened.SetActive(true);
            if (open != null) open.Play();
            opened = true;
        }
        else
        {
            // KONDISI TUTUP PINTU
            door_closed.SetActive(true);
            door_opened.SetActive(false);
            if (close != null) close.Play();
            opened = false;
        }

        UpdateTextUI(inventory);
    }

    // Fungsi pembantu untuk mengaktifkan Coroutine Warn Text
    void TampilkanPeringatan(string pesan)
    {
        if (warnText != null && textWarnKomponen != null)
        {
            // Jika ada peringatan sebelumnya yang masih berjalan, matikan dulu agar tidak bentrok
            if (warnCoroutine != null) StopCoroutine(warnCoroutine);
            
            warnCoroutine = StartCoroutine(ProsesTampilkanWarnText(pesan));
        }
    }

    // Coroutine untuk memunculkan teks peringatan selama 2.5 detik lalu hilang otomatis
    IEnumerator ProsesTampilkanWarnText(string pesan)
    {
        textWarnKomponen.text = pesan;
        warnText.SetActive(true);

        yield return new WaitForSeconds(2.5f); // Durasi teks peringatan nangkring di layar

        warnText.SetActive(false);
    }
}