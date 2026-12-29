using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text scoreText;
    public Text highScoreText;

    int score = 0;
    int highScore = 0;
    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score.ToString() + " Points";
        if (score > highScore)
        {
            highScore = score;
            highScoreText.text = "High score: " + highScore.ToString() + " Points";
            PlayerPrefs.SetInt("HighScore", highScore);
        }
    }

    private void CheckHighScore()
    {
        if (score > highScore)
        {
            highScore = score;
            highScoreText.text = "High score: " + highScore.ToString() + " Points";
            // Optionally, save high score using PlayerPrefs
            PlayerPrefs.SetInt("HighScore", highScore);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        scoreText.text = "Score: " + score.ToString() + " Points";
        highScoreText.text = "High score: " + highScore.ToString() + " Points";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
