using UnityEngine;

public class mouse_movement : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    float xRotation = 0f;
    float yRotation = 0f;
    [SerializeField] float topClamp = 90f;
    [SerializeField] float bottomClamp = -90f;


    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; 
    }


    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp (xRotation, bottomClamp, topClamp);
        yRotation += mouseX;
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);

    }
}
