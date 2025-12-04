using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    [Header("Car Prefab")]
    [SerializeField] GameObject carPrefab;
    [SerializeField] Sprite[] carSprite;

    [Header("Spawn Settings")]
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] float minSpawnInterval = 10f;
    [SerializeField] float maxSpawnInterval = 20f;

    private float spawnTimer;

    void Start()
    {
        ResetSpawnTimer();
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnCar();
            ResetSpawnTimer();
        }
    }

    void SpawnCar()
    {
        // Random spawn point
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Instantiate car
        GameObject newCar = Instantiate(carPrefab, spawnPoint.position, spawnPoint.rotation);
        newCar.transform.SetParent(transform);
        newCar.GetComponent<SpriteRenderer>().sprite = carSprite[Random.Range(0, carSprite.Length)];
        
        Car carScript = newCar.GetComponent<Car>();

        float randomSpeed = Random.Range(3, 5);

        // Flip direction if spawn at positive X
        if (spawnPoint.position.x > 0)
        {
            Vector3 scale = newCar.transform.localScale;
            scale.x = -Mathf.Abs(scale.x); // Flip X scale
            newCar.transform.localScale = scale;

            carScript.speed = -Mathf.Abs(randomSpeed); // Move left
        }
        else
        {
            carScript.speed = Mathf.Abs(randomSpeed); // Move right
        }
    }

    void ResetSpawnTimer()
    {
        spawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }
}
