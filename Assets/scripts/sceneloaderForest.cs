

using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneloaderForest : MonoBehaviour
{
    public pickupscript pickup;
    [SerializeField] private GameObject stick;
    Rigidbody rb;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("forest");
        }

    }

}