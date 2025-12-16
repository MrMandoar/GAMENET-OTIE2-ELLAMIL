using UnityEngine;
using Mirror;

public class PlayerCamera : NetworkBehaviour
{
    public float mouseSensitivity = 150f;
    float xRotation = 0f;

    Transform cam;

    void Start()
    {
        if (!isLocalPlayer)
            return;

        cam = Camera.main.transform;
        cam.SetParent(transform);
        cam.localPosition = new Vector3(0f, 1.6f, 0f);
        cam.localRotation = Quaternion.identity;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!isLocalPlayer)
            return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        cam.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }


}