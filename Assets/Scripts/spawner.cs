using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public GameObject bombPrefab;
    public GameObject lifePrefab;
    public GameObject nukePrefab;
    public float spawnInterval = 0.8f;
    public float xRange = 8f;
    public float spawnY = 6f;
    [Range(0f, 1f)] public float bombChance = 0.25f;
    [Range(0f, 1f)] public float lifeChance = 0.10f;
    [Range(0f, 1f)] public float nukeChance = 0.05f;

    float timer;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            float roll = Random.value;
            GameObject prefab = coinPrefab;
            if (nukePrefab != null && roll < nukeChance)
                prefab = nukePrefab;
            else if (lifePrefab != null && roll < nukeChance + lifeChance)
                prefab = lifePrefab;
            else if (roll < nukeChance + lifeChance + bombChance)
                prefab = bombPrefab;
            if (prefab == null) return;
            Vector3 pos = new Vector3(Random.Range(-xRange, xRange), spawnY, 0f);
            Instantiate(prefab, pos, Quaternion.identity);
        }
    }
}
