using UnityEngine;

public class stick : MonoBehaviour
{
    [SerializeField] public firemenager fireTime;
    Rigidbody rb;
    [SerializeField] private float fireRefill= 1;
    void Start()
    {
       GetComponent<Rigidbody>();
    }


    void OnTriggerEnter(Collider other)
    { 
        if (other.gameObject.CompareTag("Fire"))
        {
            fireTime.fireTime += fireRefill;
            Destroy(gameObject);
        }
    }
}
