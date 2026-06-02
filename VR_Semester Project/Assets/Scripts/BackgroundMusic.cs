using UnityEngine;
using UnityEngine.UI;

public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic instance;
    private AudioSource audioSource;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;
    public Image soundImage;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
    }

    public void ToggleMusic()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
            soundImage.sprite = soundOffSprite;
        }
        else
        {
            audioSource.Play();
            soundImage.sprite = soundOnSprite;
        }
    }
}