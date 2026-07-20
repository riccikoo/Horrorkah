using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SenterPickup : MonoBehaviour
{
    public GameObject intText;
    public SenterMekanik senterDiTangan; 

    [Header("Mekanik Baru Setelah Pickup")]
    public GameObject afterSenter;         
    public SpeakerController speakerController; 
    public AudioClip audioBaru;            

    [Header("Jump Scare Settings")]
    public CameraShake cameraShake; 
    public float shakeDuration = 0.5f; 
    public float shakeMagnitude = 0.2f; 

    private Text textKomponen;

    void Start()
    {
        if (intText != null)
        {
            textKomponen = intText.GetComponent<Text>();
        }

        if (cameraShake == null && Camera.main != null)
        {
            cameraShake = Camera.main.GetComponent<CameraShake>();
        }
    }

    public void UpdateTextUI()
    {
        if (textKomponen != null)
        {
            textKomponen.text = "Ambil Senter (E)";
        }
    }

    public void InteractPintu() 
    {
        AmbilSenter();
    }

    void AmbilSenter()
    {
        // 1. Matikan teks interaksi "Ambil Senter (E)"
        if (intText != null)
        {
            intText.SetActive(false); 
        }

        // 2. Aktifkan senter di tangan & munculkan teks panduan (F)
        if (senterDiTangan != null)
        {
            senterDiTangan.Ambil(); 
        }

        // 3. Munculkan GameObject AfterSenter
        if (afterSenter != null)
        {
            afterSenter.SetActive(true);
        }

        // 4. Picu Camera Shake
        if (cameraShake != null)
        {
            cameraShake.Shake(shakeDuration, shakeMagnitude);
        }

        // 5. Panggil fungsi audio di Speaker/Sphere
        if (speakerController != null)
        {
            speakerController.GantiDanMatiOtomatis(audioBaru);
        }

        // 6. Hancurkan objek senter di lantai
        Destroy(gameObject); 
    }
}