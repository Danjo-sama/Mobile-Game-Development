
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    public GameObject platformPrefab;
    public float spawnInterval = 2f;
    public float minHeight = 0.2f;
    public float maxHeight = 0.8f;
    public float minLength = 1f;
    public float maxLength = 4f;
    public float spawnDistance = 2f;

    public float startingSpeed = 5f;
    public float speedIncreaseRate = 0.1f;
    public float maxSpeed = 12f;

    private float spawnTimer;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        spawnTimer = spawnInterval;
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnPlatform();

            spawnTimer = spawnInterval;
        }
    }

    void SpawnPlatform()
    {
        float randomHeight = Random.Range(minHeight, maxHeight);

        float cameraDepth = -cam.transform.position.z;

        Vector3 spawnPosition = cam.ViewportToWorldPoint(
            new Vector3(1f, randomHeight, cameraDepth)
        );

        spawnPosition.x += spawnDistance;

        float randomLength = Random.Range(minLength, maxLength);

        GameObject newPlatform = Instantiate(
            platformPrefab,
            spawnPosition,
            Quaternion.identity
        );
        
        Vector3 platformScale = newPlatform.transform.localScale;

        platformScale.x = randomLength;

        newPlatform.transform.localScale = platformScale;
    }
}
