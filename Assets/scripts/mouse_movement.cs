using System.Runtime.CompilerServices;
using Unity.Hierarchy;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Animations;

public class mouse_movement : MonoBehaviour
{
  private float yaw = 0f, pitch = 0f;
  private Rigidbody rb;
  [SerializeField] float Speed = 4f;
  [SerializeField] float Sensitivity = 40;
  [SerializeField] float Sprint = 2f;
 [SerializeField]private float currentSpeed;
 
    [SerializeField] pickupscript Pickup;
    private bool CanSprint;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState= CursorLockMode.Locked;
        currentSpeed = Speed;
    }
    private void Update()
    {
        Look();
        if (Input.GetKeyDown(KeyCode.LeftShift) && (CanSprint==true))
        {
            currentSpeed *= Sprint;
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift) && (CanSprint == true))
        {
            currentSpeed = Speed;
        }
        if (Pickup.isHolding == true)
        {
            CanSprint = false;
        }
        else 
        {
            CanSprint = true;
        }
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
        Vector2 axis = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"))*currentSpeed;
        Vector3 forward = new Vector3(-Camera.main.transform.right.z, 0, Camera.main.transform.right.x);
        Vector3 wishdirection = (forward * axis.y + Camera.main.transform.right * axis.x + Vector3.up * rb.linearVelocity.y);
        rb.linearVelocity = wishdirection;
    }
}
