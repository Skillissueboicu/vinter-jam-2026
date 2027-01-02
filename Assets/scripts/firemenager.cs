using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class firemenager : MonoBehaviour
{
   [SerializeField] private Image firebar;
    public float fireTime = 1f;
    [SerializeField] private float demagetoFire= 0.01f;
    [SerializeField] private float demageLimit = 0.5f;
    [SerializeField] GameObject Player;

    [SerializeField] private float scoreMultiplier = 1;
    public ScoreManager currentScore;

    void Start()
    {
        
    }

     void Update()
    {
        demagetoFire += ScoreManager.currentScore * scoreMultiplier;

        fireTime -= demagetoFire*Time.deltaTime;
        if (demagetoFire > demageLimit)
        {
            demagetoFire = demageLimit;
        }
   
        if (fireTime > 1f)
        {
            fireTime = 1f;
        }

        firebar.fillAmount = fireTime / 1f;
        if (fireTime <= 0)
        {
            Destroy(Player);
        }
    }
}
