using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 100f;

    private float rotationX = 0f;
    private Camera cam;
    private bool isReady = false;

    void Start()
    {
        cam = GetComponentInChildren<Camera>();

        if (cam == null)
        {
            Debug.LogError("Camera introuvable !");
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isReady = true;
        Debug.Log("Player prêt !");
    }

    void Update()
    {
        if (!isReady) return;

        MovePlayer();
        RotateCamera();
    }

    void MovePlayer()
    {
        float h = 0f;
        float v = 0f;

        // Vérifie chaque touche individuellement
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed ||
                Keyboard.current.upArrowKey.isPressed) v = 1f;

            if (Keyboard.current.sKey.isPressed ||
                Keyboard.current.downArrowKey.isPressed) v = -1f;

            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed) h = -1f;

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed) h = 1f;
        }

        Vector3 move = transform.right * h
                     + transform.forward * v;
        transform.position += move * speed * Time.deltaTime;
    }

    void RotateCamera()
    {
        if (Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * mouseSensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * mouseSensitivity * Time.deltaTime;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
        cam.transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
}