using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    AudioMaanager audio;

    void Start()
    {
        audio = FindObjectOfType<AudioMaanager>();
        currentHealth = maxHealth;
        UiManager.Instance.UpdateBaseHealth(currentHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UiManager.Instance.UpdateBaseHealth(currentHealth);

        UiManager.Instance.ShowDamageFlash();
        audio.PlayHitClip();

        if (currentHealth <= 0)
        {
            audio.PlayOverClip();
            GameManager.Instance.GameOver();
        }
    }
}