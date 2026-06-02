using UnityEngine;
using TMPro;
using System.Collections;


public class ScoreChecker : MonoBehaviour
{
    public GameObject[] bowlingBalls;
    public ScoreManager scoreManager;
    public CountDownTimer countDownTimer;
    public TMP_Text gameOverText;
    public int scoreToWin = 0;
    private bool gameOver = false;

    void Start()
    {
        gameOverText.gameObject.SetActive(false);
    }
    void Update()
    {
        if (!gameOver)
        {
            if(scoreManager.totalScore >= scoreToWin)
            {
                gameOver = true;
                ShowWin();
            }

            else if (countDownTimer.timeRemaining <= 0)
            {
                gameOver = true;
                ShowLose();
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("BowlingBall") && !gameOver)
        {
                collision.gameObject.GetComponent<BowlingBall>().ResetBall();
                StartCoroutine(ResetAfterDelay());
        }
    }

    IEnumerator ResetAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        scoreManager.ResetPins();
        // scoreManager.CountKnockedPins();
    }
    void ShowWin()
    {
        gameOverText.gameObject.SetActive(true);
        gameOverText.text = 
        "You Win!\nFinal Score: " + 
        scoreManager.totalScore + 
        "\nGreat Bowling!";
        countDownTimer.PauseTimer();

        for (int i = 0; i < bowlingBalls.Length; i++)
        {
            bowlingBalls[i].GetComponent<SphereCollider>().enabled = false;    
        }
    }
    void ShowLose()
    {
        gameOverText.gameObject.SetActive(true);
        gameOverText.text = 
        "So Close!\nFinal Score: " + 
        scoreManager.totalScore + 
        "\nTry Again!";
        countDownTimer.PauseTimer();
        
        for (int i = 0; i < bowlingBalls.Length; i++)
        {
            bowlingBalls[i].GetComponent<SphereCollider>().enabled = false;    
        }
    }    
}
