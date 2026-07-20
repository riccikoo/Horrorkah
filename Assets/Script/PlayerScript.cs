using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; 

[RequireComponent(typeof(CharacterController))]
public class PlayerScript : MonoBehaviour
{
    public float walkingSpeed = 7.5f;
    public float runningSpeed = 11.5f;
    public float jumpSpeed = 8.0f;
    public float gravity = 20.0f;
    public Camera playerCamera;
    public float lookSpeed = 0.1f; 
    public float lookXLimit = 45.0f;

    private CharacterController characterController;
    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;

    [HideInInspector]
    public bool canMove = true;

    // Variabel Input
    private Vector2 inputMove = Vector2.zero;
    private Vector2 inputLook = Vector2.zero;
    private bool isRunning = false;
    private bool jumpPressed = false;

    void Start()
    {
        characterController = GetComponent<CharacterController>();

        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Event dari Player Input (Behavior: Send Messages)
    public void OnMove(InputValue value)
    {
        inputMove = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        inputLook = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        jumpPressed = value.isPressed;
    }

    void Update()
    {
        // 1. CEK STATUS SPRINT SECARA REAL-TIME DARI KEYBOARD
        // Berlari HANYA jika Shift ditekan DAN karakter bergerak ke depan (W)
        if (Keyboard.current != null)
        {
            bool shiftDitekan = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
            isRunning = shiftDitekan && (inputMove.y > 0);
        }

        // 2. HITUNG KECEPATAN GERAK
        float currentSpeed = isRunning ? runningSpeed : walkingSpeed;

        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float curSpeedX = canMove ? currentSpeed * inputMove.y : 0;
        float curSpeedY = canMove ? currentSpeed * inputMove.x : 0;
        
        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        // Fitur Lompat
        if (jumpPressed && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpSpeed;
        }
        else
        {
            moveDirection.y = movementDirectionY;
        }

        // Efek Gravitasi
        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        // Jalankan pergerakan karakter
        characterController.Move(moveDirection * Time.deltaTime);

        // Rotasi Kamera & Player
        if (canMove)
        {
            rotationX += -inputLook.y * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            
            transform.rotation *= Quaternion.Euler(0, inputLook.x * lookSpeed, 0);
        }

        // Reset state jump
        jumpPressed = false;
    }
}