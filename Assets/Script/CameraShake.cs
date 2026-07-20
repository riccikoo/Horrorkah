using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    // Fungsi ini dipanggil dari mana saja untuk memicu guncangan
    public void Shake(float duration, float magnitude)
    {
        StartCoroutine(ProcessShake(duration, magnitude));
    }

    private IEnumerator ProcessShake(float duration, float magnitude)
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            // Acak posisi X dan Y sedikit dari posisi asli
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;

            yield return null; // Tunggu ke frame berikutnya
        }

        // Kembalikan posisi kamera ke posisi asal setelah selesai
        transform.localPosition = originalPos;
    }
}