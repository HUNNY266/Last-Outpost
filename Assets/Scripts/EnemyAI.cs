using UnityEngine;
using UnityEngine.UI;

public class EnemyAI : MonoBehaviour
{
    public float speed = 2f;
    public int health = 3;
    public int damageToBase = 10;

    private Transform baseTarget;

    private SpriteRenderer sr;

    Vector3 targetScale;

    // HealthBar
    public Image healthFill;

    private int maxHealth;

    // Healthbar follow enemy
    public Transform healthBarCanvas;

    //Particle effect
    public GameObject deathEffect;

    AudioMaanager audio;

    void Start()
    {
        audio = FindObjectOfType<AudioMaanager>();

        baseTarget = GameObject.FindGameObjectWithTag("Base").transform;

        sr = GetComponent<SpriteRenderer>();

        targetScale = transform.localScale;
        transform.localScale = Vector3.zero;

        maxHealth = health;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale,
            targetScale,
            8f * Time.deltaTime);

        if (GameManager.Instance.isGameOver) return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            baseTarget.position,
            speed * Time.deltaTime
        );

        Vector2 direction = baseTarget.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + 90f);

        if (healthBarCanvas != null)
        {
            healthBarCanvas.position = transform.position + new Vector3(0, 0.8f, 0);
            healthBarCanvas.rotation = Quaternion.identity;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            audio.PlayDamageClip();
            GameManager.Instance.AddScore(10);
            Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }

        sr.color = Color.red;
        Invoke(nameof(ResetColor), 0.1f);

        healthFill.fillAmount = (float)health / maxHealth;
    }
    
    void ResetColor()
    {
        sr.color = Color.white;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
     if (collision.gameObject.CompareTag("Base"))
     {
        BaseHealth baseHealth = collision.gameObject.GetComponentInParent<BaseHealth>();

            if (baseHealth != null)
         {
            baseHealth.TakeDamage(damageToBase);
          }
         else
          {
            Debug.LogError("BaseHealth script Base parent/child par nahi mila");
            }

         if (CameraShake.Instance != null)
          {
            CameraShake.Instance.Shake();
         }
            else
          {
            Debug.LogError("CameraShake script Main Camera par attach nahi hai");
          }

           Destroy(gameObject);
        }
    }
}
