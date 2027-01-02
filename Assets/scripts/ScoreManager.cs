using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text ScoreText;
    static public float currentScore = 0;
    [SerializeField] private float scoreIncrease = 1;

    void Start()
    {
        currentScore = 0;
    }

    void Update()
    {
        currentScore += scoreIncrease * Time.deltaTime;
        ScoreText.text = $"Score: {Mathf.Round(currentScore)}";
    }
}
