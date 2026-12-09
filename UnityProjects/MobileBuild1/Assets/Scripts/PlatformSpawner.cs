
using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    //platform measurements
    public GameObject platformPrefab;
    public float spawnInterval = 2f;
    public float minHeight = 0.2f;
    public float maxHeight = 0.8f;
    public float minLength = 1f;
    public float maxLength = 4f;
    public float spawnDistance = 2f;

    //speed / difficulty 
    public float startingSpeed = 5f;
    public float speedIncreaseRate = 0.1f;
    public float maxSpeed = 12f;

    private float spawnTimer;
    private float elapsedTime;
    private float currentSpeed;

    //spikes details
    public GameObject spikePrefab;
    public float spikeSpawnChance = 0.25f;
    public float spikeHeightOffset = 0.5f;
    private Camera cam;

    private List<PlatformManage> activePlatforms =
        new List<PlatformManage>();
    void Start()
    {
        cam = Camera.main;
        spawnTimer = spawnInterval;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        currentSpeed = Mathf.Min(
            startingSpeed + elapsedTime * speedIncreaseRate,
            maxSpeed
        );


        activePlatforms.RemoveAll(platform => platform == null);

        foreach (PlatformManage platform in activePlatforms)
        {
            platform.moveSpeed = currentSpeed;
        }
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

        PlatformManage movement =
            newPlatform.GetComponent<PlatformManage>();

        if (movement != null)
        {
            movement.moveSpeed = currentSpeed;
            activePlatforms.Add(movement);
        }
        if (Random.value < spikeSpawnChance)
        {
            Vector3 spikePosition = newPlatform.transform.position;

            spikePosition.y += spikeHeightOffset;

            GameObject newSpike = Instantiate(
                spikePrefab,
                spikePosition,
                Quaternion.identity,
                newPlatform.transform
            );
        }
    }
}

