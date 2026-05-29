using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOver : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI finalWaveText;

    void Start()
    {
        finalScoreText.text = "FINAL SCORE : " + PlayerPrefs.GetInt("FinalScore");
        finalWaveText.text = "WAVES SURVIVED : " + PlayerPrefs.GetInt("FinalWave");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}