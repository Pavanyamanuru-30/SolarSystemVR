using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 20f;
    public float mouseSensitivity = 200f;
    public float scrollSpeed = 500f;

    float xRotation = 0f;
    float yRotation = 0f;

    void Update()
    {
        // -------- MOUSE LOOK (ONLY WHEN HOLDING LEFT CLICK) --------
        if (Input.GetMouseButton(0)) // Left mouse button
        {
            // Lock cursor
            Cursor.lockState = CursorLockMode.Locked;

            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            yRotation += mouseX;
            xRotation -= mouseY;

            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
        }
        else
        {
            // Unlock cursor when not holding
            Cursor.lockState = CursorLockMode.None;
        }

        // -------- MOVEMENT --------
        float x = Input.GetAxis("Horizontal"); // A / D
        float z = Input.GetAxis("Vertical");   // W / S

        Vector3 move = transform.right * x + transform.forward * z;
        transform.position += move * moveSpeed * Time.deltaTime;

        // -------- UP / DOWN --------
        if (Input.GetKey(KeyCode.E))
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.Q))
            transform.position += Vector3.down * moveSpeed * Time.deltaTime;

        // -------- ZOOM --------
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        transform.position += transform.forward * scroll * scrollSpeed * Time.deltaTime;
    }
}