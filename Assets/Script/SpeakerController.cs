using System.Collections;
using UnityEditor.PackageManager;
using UnityEngine;

public class SpeakerController : MonoBehaviour
{
    private AudioSource speakerAudio;

    [Header("Referensi Bola/Sphere")]
    public AudioSource sphereAudio;
    public Light sphereLight; // Tarik AudioSource dari objek Sphere ke sini
    public MeshRenderer spehereMesh;

    void Awake()
    {
        speakerAudio = GetComponent<AudioSource>();
    }

    // Fungsi ini dipanggil dari script SenterPickup saat mengambil senter
    public void GantiDanMatiOtomatis(AudioClip clipBaru = null)
    {
        StartCoroutine(ProsesMatiSpeakerDanNyalakanSphere());
    }

    private IEnumerator ProsesMatiSpeakerDanNyalakanSphere()
    {
        // 1. Matikan AudioSource pada Speaker ini
        if (speakerAudio != null)
        {
            speakerAudio.Stop();
            speakerAudio.enabled = false; // Mematikan komponen AudioSource di speaker
        }

        // 2. Mainkan AudioSource pada Sphere
        if (sphereAudio != null)
        {
            sphereAudio.enabled = true; // Pastikan komponen aktif
            sphereLight.enabled = false;
            spehereMesh.enabled = false;
            sphereAudio.volume = 1.0f;
            sphereAudio.loop = false;
            sphereAudio.Play();

            // Tunggu sampai audio di Sphere selesai diputar
            if (sphereAudio.clip != null)
            {
                yield return new WaitForSeconds(sphereAudio.clip.length);
            }

            // 3. Matikan AudioSource di Sphere setelah lagunya selesai
            sphereAudio.Stop();
        }
    }
}