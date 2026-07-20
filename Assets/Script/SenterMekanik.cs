using System.Collections;
using UnityEngine;
using UnityEngine.UI; 
using TMPro; 
using UnityEngine.InputSystem;

public class SenterMekanik : MonoBehaviour
{
    [Header("Komponen Senter")]
    public Light senterLight;       

    [Header("Audio Senter")]
    public AudioSource audioSource; // Tarik AudioSource di Senter ke sini
    public AudioClip suaraOn;       // Efek suara saat senter NYALA
    public AudioClip suaraOff;      // Efek suara saat senter MATI

    [Header("UI Peringatan Senter")]
    public GameObject warnTextObject; 
    public float durasiPesan = 2f;

    private bool isSenterOn = false;

    void Awake()
    {
        if (senterLight != null)
        {
            senterLight.enabled = false;
        }

        // Ambil komponen AudioSource otomatis jika lupa ditarik di Inspector
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            ToggleSenter();
        }
    }

    public void Ambil()
    {
        gameObject.SetActive(true);

        isSenterOn = false;
        if (senterLight != null)
        {
            senterLight.enabled = false;
        }

        if (warnTextObject != null)
        {
            IsiTeksPeringatan("Tekan F untuk on/off senter");
            StartCoroutine(TampilkanTeksSementara());
        }
    }

    public void ToggleSenter()
    {
        isSenterOn = !isSenterOn;

        if (senterLight != null)
        {
            senterLight.enabled = isSenterOn;
        }

        // Cek status senter untuk menentukan suara mana yang diputar
        if (isSenterOn)
        {
            MainkanSuara(suaraOn);  // Putar suara ON jika senter menyala
        }
        else
        {
            MainkanSuara(suaraOff); // Putar suara OFF jika senter mati
        }
    }

    private void MainkanSuara(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void IsiTeksPeringatan(string pesan)
    {
        Text legacyText = warnTextObject.GetComponent<Text>();
        if (legacyText != null)
        {
            legacyText.text = pesan;
            return;
        }

        TextMeshProUGUI tmpText = warnTextObject.GetComponent<TextMeshProUGUI>();
        if (tmpText != null)
        {
            tmpText.text = pesan;
        }
    }

    private IEnumerator TampilkanTeksSementara()
    {
        warnTextObject.SetActive(true);

        yield return new WaitForSeconds(durasiPesan);

        warnTextObject.SetActive(false);
    }
}