using UnityEngine;
using TMPro;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public float spawnRate = 2f;
    public float spawnDistance = 8f;

    public int waveNumber = 1;
    public int enemiesPerWave = 5;

    private int enemiesSpawned;
    private float timer;

    public TextMeshProUGUI waveText;

    public GameObject waveCompleteText;

    void Start()
    {
        UpdateWaveUI();
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        timer += Time.deltaTime;

        if (timer >= spawnRate && enemiesSpawned < enemiesPerWave)
        {
            SpawnEnemy();

            enemiesSpawned++;
            timer = 0f;
        }

        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0
            && enemiesSpawned >= enemiesPerWave)
        {
            NextWave();
        }
    }

    void SpawnEnemy()
    {
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        Vector2 spawnPos = randomDir * spawnDistance;

        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        EnemyAI ai = enemy.GetComponent<EnemyAI>();

        ai.health += waveNumber;
        ai.speed += waveNumber * 0.1f;
    }

    void NextWave()
    {
        waveNumber++;

        enemiesSpawned = 0;
        enemiesPerWave += 2;

        if (spawnRate > 0.5f)
            spawnRate -= 0.1f;

        UpdateWaveUI();

        waveCompleteText.SetActive(true);

        Invoke(nameof(HideWaveText), 2f);
    }

    void UpdateWaveUI()
    {
        if (waveText != null)
            waveText.text = "Wave: " + waveNumber;
    }

    void HideWaveText()
    {
        waveCompleteText.SetActive(false);
    }
}