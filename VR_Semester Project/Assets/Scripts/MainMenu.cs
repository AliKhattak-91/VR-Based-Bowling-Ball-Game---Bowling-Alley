using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void OnStartButton()
    {
        SceneManager.LoadScene("Level 1");
    }
    
    public void OnExitButton()
    {
        #if UNITY_EDITOR    
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
            
    }
}
