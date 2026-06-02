using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public Pin[] pins;
    public int totalScore = 0;
    public TMP_Text scoreText;

    void Start()
    {
        scoreText.text = "Score: " + totalScore;
    }

    void Update()
    {
        CountKnockedPins();
    }

    public void CountKnockedPins()
    {
        foreach (Pin p in pins)
        {
            if (p == null) continue;

            if (p.isKnockedDown && !p.isCounted)
            {
                p.isCounted = true;
                totalScore++;
                scoreText.text = "Score: " + totalScore;
                Debug.Log(totalScore);

                p.gameObject.SetActive(false);
            }
        }
    }

    public void ResetPins()
    {
        foreach (Pin p in pins)
        {
            if (p == null) continue;
            p.ResetPin();
        }

        // totalScore = 0;
        // scoreText.text = "Score: " + totalScore;
    }
}