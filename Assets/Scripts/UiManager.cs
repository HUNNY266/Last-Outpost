using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI baseHealthText;
    public TextMeshProUGUI timerText;
    private float gameTime;
    public GameObject PauseMenu;

    public Image damageFlash;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
          gameTime += Time.deltaTime;

          int minutes = Mathf.FloorToInt(gameTime / 60);
          int seconds = Mathf.FloorToInt(gameTime % 60);

          timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }

    public void UpdateBaseHealth(int health)
    {
        baseHealthText.text = "Base HP: " + health;
    }

    public void ShowDamageFlash()
    {
         StartCoroutine(DamageFlashRoutine());
    }

    IEnumerator DamageFlashRoutine()
    {
     Color c = damageFlash.color;
        c.a = 0.35f;
        damageFlash.color = c;

        yield return new WaitForSeconds(0.08f);

        c.a = 0f;
     damageFlash.color = c;
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        PauseMenu.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        PauseMenu.SetActive(false);
    } 
}