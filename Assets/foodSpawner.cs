using UnityEngine;

public class foodSpawner : MonoBehaviour
{
    public GameObject[] foodPrefabs;
    public float spawnRate = .2f;
    private float timer = 0;

    public float poopSpawnChance = 0.2f;
    public GameObject poopPrefab;

    public GameObject HeartPickup;
    public float heartSpawnChance = 0.1f;

    public GameObject magnetPrefab;
    public float magnetSpawnChance = 0.05f;

    public GameObject doublePointsPrefab;
    public float doublePointsSpawnChance = 0.03f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            spawnFood();
            timer = 0;
        }
    }

    void spawnFood()
    {
        float screenLeft = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0)).x;
        float screenRight = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;
        float screenTop = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0)).y;
        float screenBottom = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0)).y;

        float spawnX = screenRight + 2f;
        float spawnY = Random.Range(screenBottom, screenTop);

        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0);

        GameObject chosenFood;

        float rand = Random.value;

        if (rand < doublePointsSpawnChance)
        {
            chosenFood = doublePointsPrefab;
        }
        else if (rand < doublePointsSpawnChance + magnetSpawnChance)
        {
            chosenFood = magnetPrefab;
        }
        else if (rand < doublePointsSpawnChance + magnetSpawnChance + heartSpawnChance)
        {
            chosenFood = HeartPickup;
        }
        else if (rand < doublePointsSpawnChance + magnetSpawnChance + heartSpawnChance + poopSpawnChance)
        {
            chosenFood = poopPrefab;
        }
        else
        {
            chosenFood = foodPrefabs[Random.Range(0, foodPrefabs.Length)];
        }

        Instantiate(chosenFood, spawnPos, transform.rotation);
    }
}