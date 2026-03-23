using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 20f;
    public float mouseSensitivity = 100f;

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // MOUSE LOOK
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        transform.localRotation = Quaternion.Euler(xRotation, transform.localEulerAngles.y + mouseX, 0f);

        // MOVEMENT
        float forward = Input.GetAxis("Vertical");   // W/S
        float side = Input.GetAxis("Horizontal");    // A/D

        Vector3 move = transform.forward * forward + transform.right * side;
        transform.position += move * speed * Time.deltaTime;
    }
}