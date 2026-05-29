using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score;
    public bool isGameOver;
    
    void Awake()
    {
        Instance = this;
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;

        score += amount;
        UiManager.Instance.UpdateScore(score);
    }

    public void GameOver()
    {
        isGameOver = true;

        PlayerPrefs.SetInt("FinalScore", score);

        int wave = FindObjectOfType<EnemySpawner>().waveNumber;
        PlayerPrefs.SetInt("FinalWave", wave);

        SceneManager.LoadScene("GameOver");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}