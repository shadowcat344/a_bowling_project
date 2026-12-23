using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using NUnit.Framework;

public class ScoreCounter : MonoBehaviour
{
    public Transform player;
    public TextMeshProUGUI scoreText;
    //public TextMeshProUGUI localScoreText;
    public TextMeshProUGUI totalScoreText;
    //public TextMeshProUGUI levelText;
    //public TextMeshProUGUI calloutText;



    public int score;
    public static int totalScore;

    //public int level;
    //public static List<int> rolls = new List<int>();
    //private Coroutine calloutRoutine;
    //void start()
    //{
    //   if (calloutText!= null)
    //    {
    //        calloutText.gameObject.SetActive(false);
    //    }
    //}
    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Level Score: " + score.ToString();
        totalScoreText.text = "Total Score: " + totalScore.ToString();


        //levelText.text = "Level: " + SceneManager.GetActiveScene().buildIndex.ToString();
    }
}
