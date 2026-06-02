using UnityEngine;
using UnityEngine.SceneManagement;

public class Level1Menu : MonoBehaviour
{
    public void MainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void RestartLevel()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    public void NextLevel()
    {
        SceneManager.LoadScene("Level 2");
    }
}
