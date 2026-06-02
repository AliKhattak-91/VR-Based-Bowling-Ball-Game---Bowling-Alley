using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;


public class GameStartButtonPush : MonoBehaviour
{
    public bool hasGameStarted = false;
    public CountDownTimer countDownTimer;

    void Start()
    {
        var interactable = GetComponent<XRSimpleInteractable>();
        interactable.selectEntered.AddListener(x => GameStart());
    }

    private void GameStart()
    {
        hasGameStarted = true;
        Debug.Log(hasGameStarted);
        countDownTimer.ResumeTimer();
    }
}
