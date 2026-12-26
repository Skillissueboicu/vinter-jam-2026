using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Animations;

public class mouse_movement : MonoBehaviour
{
  private float yaw = 0f, pitch = 0f;
  private Rigidbody rb;
  [SerializeField] float Speed = 4f;
  [SerializeField] float Sensitivity = 40;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState= CursorLockMode.Locked;
    }
    private void Update()
    {
        Look();
    }
    private void Look()
    {
        pitch -= Input.GetAxisRaw("Mouse Y") * Sensitivity;
        pitch = Mathf.Clamp(pitch, -90f, 90f);
        yaw += Input.GetAxisRaw("Mouse X") * Sensitivity;
        Camera.main.transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }
    
   private void FixedUpdate()
   {
        Move();
   }
    private void Move()
    {
        Vector2 axis = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"))*Speed;
        Vector3 forward = new Vector3(-Camera.main.transform.right.z, 0, Camera.main.transform.right.x);
        Vector3 wishdirection = (forward * axis.y + Camera.main.transform.right * axis.x + Vector3.up * rb.linearVelocity.y);
        rb.linearVelocity = wishdirection;
    }
}
