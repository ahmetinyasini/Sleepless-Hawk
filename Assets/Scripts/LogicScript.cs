using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public int playerHS;
    public Text highScoreText;
    public Text scoreText;
    public GameObject gameOverScreen;
    public AudioClip scoreEffect;
    public AudioSource scoreSound;
    public AudioClip loseEffect;
    public AudioSource loseSound;


    public void Start()
    {
        playerHS = PlayerPrefs.GetInt("highscore", 0);
        highScoreText.text = playerHS.ToString();
        
    }

    public void AddScore(int scoreToAdd)
    {
        playerScore += scoreToAdd;
        scoreText.text = playerScore.ToString();
        scoreSound.clip = scoreEffect;
        scoreSound.Play();

        if (playerHS < playerScore)
        {
            playerHS = playerScore;
            highScoreText.text = playerHS.ToString();
        }
    }
    
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void GameOver()
    {
        loseSound.clip = loseEffect;
        loseSound.Play();
        if (playerScore==playerHS)
        {
            PlayerPrefs.SetInt("highscore", playerScore);
        }
        gameOverScreen.SetActive(true);
    }

    

}
