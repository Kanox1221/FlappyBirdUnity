using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;
    public Text highestScoreText;
    public GameObject gameOverScreen;
    public AudioSource scoreSound;
    public AudioSource gameOverSound;
    private bool gameOverSoundPlayed = false;
    private bool isGamePlaying = true;
    private int currentScore = 0;
    

    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd)
    {
        if (isGamePlaying)
        {
            playerScore = playerScore + scoreToAdd;
            scoreText.text = playerScore.ToString();
            scoreSound.Play();
            currentScore++;
        }
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        gameOverSoundPlayed = false;
        isGamePlaying = true;
        currentScore = 0;
        highestScoreText.text = "Highest Score : " + PlayerPrefs.GetInt("HighestScore", 0);
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
        if (!gameOverSoundPlayed)
        {
            gameOverSound.Play();
            gameOverSoundPlayed = true;
            isGamePlaying = false;
        }

        if (currentScore > PlayerPrefs.GetInt("HighestScore", 0))
        {
            PlayerPrefs.SetInt("HighestScore", currentScore);
        }
        
    }
}


