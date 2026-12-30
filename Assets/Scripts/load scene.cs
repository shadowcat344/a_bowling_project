using UnityEngine;
using UnityEngine.SceneManagement;
public class menu : MonoBehaviour
{
    public AudioSource uiSource;
    public AudioClip buttonClickClip;

    public void Start()
    {
        //music.stopplay
    }
    public void PlayButtonClick()
    {
        if (uiSource != null && buttonClickClip != null)
        {
            uiSource.PlayOneShot(buttonClickClip);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void StartGame()
    {
        PlayButtonClick();
        SceneManager.LoadScene("Level1");

        ScoreCounter.totalScore = 0;


    }
    public void LoadGame()
    {
        PlayButtonClick(); 
        PlayerData data = SaveSystem.LoadPlayerData();
        if (data == null)
        {
            Debug.LogError("No save data found.");
            return;
        }
        LevelCounter.level = data.level;
        ScoreCounter.totalScore = data.totalScore;
        SceneManager.LoadScene(data.level);
    }

    public void QuitGame()
    {
        PlayButtonClick();
        Debug.Log("quit");
        Application.Quit();
    }
}
