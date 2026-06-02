using TMPro;
using UnityEngine;

public class CountDownTimer : MonoBehaviour
{
    public float timeRemaining = 60f;
    public TMP_Text timerText;

    private bool timerRunning = false;

    void Update()
    {
        if (timerRunning)
        {
            if(timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                if(timeRemaining < 0)
                {
                    timeRemaining = 0;
                }
                UpdateTimerDisplay(timeRemaining);
            }
        }
    }

    void UpdateTimerDisplay(float timeToDisplay)
    {
        int seconds = Mathf.CeilToInt(timeToDisplay);
        timerText.text = "Time: " + seconds.ToString();
    }

    public void PauseTimer()
    {
        timerRunning = false;
    }
    public void ResumeTimer()
    {
        timerRunning = true;
    }
}
