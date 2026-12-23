using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public int totalScore;
    public int level;

    public PlayerData()
    {
        level = LevelCounter.level;
        totalScore = ScoreCounter.totalScore;
    }
}
