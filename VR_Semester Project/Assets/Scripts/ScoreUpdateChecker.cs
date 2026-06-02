using UnityEngine;
using TMPro;
using System.Collections;

public class ScoreUpdateChecker : MonoBehaviour
{
    public GameObject[] bowlingBalls;
    public ScoreManager scoreManager;
    public GameObject nextLevelButton;
    public TMP_Text gameOverText;
    public int maxBalls = 5;
    public int scoreToWin = 0;
    private int ballsThrown = 0;
    private bool gameOver = false;

    void Start()
    {
        gameOverText.gameObject.SetActive(false);
        nextLevelButton.SetActive(false);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("BowlingBall") && !gameOver)
        {
            ballsThrown++;

            if (ballsThrown >= maxBalls)
            {
                gameOver = true;
                collision.gameObject.GetComponent<BowlingBall>().ResetBall();
                StartCoroutine(ShowGameOver());
            }
            else
            {
                collision.gameObject.GetComponent<BowlingBall>().ResetBall();
                StartCoroutine(ResetAfterDelay());
            }
        }
    }

    IEnumerator ResetAfterDelay()
    {
        yield return new WaitForSeconds(2f); // wait for pins to settle
        scoreManager.ResetPins();
    }

    IEnumerator ShowGameOver()
    {
        yield return new WaitForSeconds(3f); 
        scoreManager.CountKnockedPins();    

        int finalScore = scoreManager.totalScore;

        gameOverText.gameObject.SetActive(true);

        if (finalScore >= scoreToWin)       
        {
            gameOverText.text = "You Win!\nFinal Score: " + finalScore + "\nGreat Bowling!";
            nextLevelButton.SetActive(true);
            
            for (int i = 0; i < bowlingBalls.Length; i++)
            {
                bowlingBalls[i].GetComponent<SphereCollider>().enabled = false;    
            }
        }
        else 
        {
            gameOverText.text = "So Close!\nFinal Score: " + finalScore + "\nTry Again!";

            for (int i = 0; i < bowlingBalls.Length; i++)
            {
                bowlingBalls[i].GetComponent<SphereCollider>().enabled = false;    
            }
        }
        
    }
}