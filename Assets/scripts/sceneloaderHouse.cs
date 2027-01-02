using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneloaderHouse : MonoBehaviour
{
    public pickupscript pickup;
    [SerializeField] private GameObject stick;
    Rigidbody rb;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("House");
        }
 
    }
}
