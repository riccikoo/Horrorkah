using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // WAJIB DIIMPORT UNTUK INPUT BARU

public class CameraBobbing : MonoBehaviour
{
    [Header("Bobbing Settings")]
    public float walkingBobbingSpeed = 14f;
    public float bobbingAmount = 0.05f;
    
    // Kita hubungkan ke PlayerScript untuk tahu komponen CharacterController-nya
    public PlayerScript player; 

    [Header("Smoothness")]
    public float smoothSpeed = 10f;

    private float timer = 0;
    private Vector3 originalLocalPosition;
    private CharacterController controller;

    void Start()
    {
        // Menyimpan posisi awal kamera relatif terhadap Player
        originalLocalPosition = transform.localPosition;
        
        if (player != null)
        {
            controller = player.GetComponent<CharacterController>();
        }
    }

    void Update()
    {
        if (player == null || controller == null) return;

        // Cek kecepatan horizontal player (mengabaikan sumbu Y/gravitasi)
        Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
        float speed = horizontalVelocity.magnitude;

        // Jika player bergerak di atas tanah, jalankan efek goyang
        if (speed > 0.1f && controller.isGrounded)
        {
            // PENGGANTI INPUT LAMA: Mengecek apakah tombol Left Shift sedang DITAHAN (isPressed)
            bool isRunning = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
            
            // Atur kecepatan goyangan: jika lari, goyangan dibuat lebih cepat dan intens
            float currentBobbingSpeed = isRunning ? walkingBobbingSpeed * 1.4f : walkingBobbingSpeed;
            float currentBobbingAmount = isRunning ? bobbingAmount * 1.5f : bobbingAmount;

            timer += Time.deltaTime * currentBobbingSpeed;
            
            // Rumus matematika menggunakan Sinus (naik-turun) dan Cosinus (kanan-kiri)
            float newY = originalLocalPosition.y + Mathf.Sin(timer) * currentBobbingAmount;
            float newX = originalLocalPosition.x + Mathf.Cos(timer / 2) * (currentBobbingAmount * 0.5f);

            Vector3 targetPosition = new Vector3(newX, newY, originalLocalPosition.z);
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * smoothSpeed);
        }
        else
        {
            // Jika diam, kembalikan posisi kamera ke posisi semula secara perlahan
            timer = 0;
            transform.localPosition = Vector3.Lerp(transform.localPosition, originalLocalPosition, Time.deltaTime * smoothSpeed);
        }
    }
}