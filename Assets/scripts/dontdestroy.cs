using UnityEditor.ShaderKeywordFilter;
using UnityEngine;

public class dontdestroy : MonoBehaviour
{
 private static GameObject[] persistentObject = new GameObject[4];
    public int objectIndex;

    void Start()
    {
        if (persistentObject[objectIndex] == null)
        {
            persistentObject[objectIndex] = gameObject;
            DontDestroyOnLoad(gameObject);
        }
        else if (persistentObject[objectIndex] != gameObject)
        {
            Destroy(gameObject);
        }
    }


}
