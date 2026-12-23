using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCounter : MonoBehaviour
{
    public TextMeshProUGUI levelText;
    public static int level;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        level = SceneManager.GetActiveScene().buildIndex;
        levelText.text = "Level: " + level.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        //level = SceneManager.GetActiveScene().buildIndex;
        //levelText.text = "Level: " + level.ToString();
    }
}
