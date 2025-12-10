using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverScreen;
    public PlayerHP player;
    public bool pauseOnGameOver = true;

    private bool over = false;

    private void Start()
    {
        if (gameOverScreen != null)
            gameOverScreen.SetActive(false);

        if (player == null)
            player = FindObjectOfType<PlayerHP>();
    }

    private void Update()
    {
        if (over) return;

        if (player == null)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        over = true;

        if (gameOverScreen)
            gameOverScreen.SetActive(true);

        if (pauseOnGameOver)
            Time.timeScale = 0;
    }

    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

