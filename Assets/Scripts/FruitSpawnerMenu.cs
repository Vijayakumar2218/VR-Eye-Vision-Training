using UnityEngine;

public class FruitSpawnerMenu : MonoBehaviour
{
    public GameObject[] fruitPrefabs;
    public int fruitCount = 8;
    public float spawnRangeX = 15f;
    public float spawnRangeY = 10f;
    public float fruitZ = 5f;

    private void Start()
    {
        SpawnFruits();
    }

    private void SpawnFruits()
    {
        for (int i = 0; i < fruitCount; i++)
        {
            if (fruitPrefabs == null || fruitPrefabs.Length == 0) return;

            GameObject prefab = fruitPrefabs[Random.Range(0, fruitPrefabs.Length)];
            Vector3 pos = new Vector3(
                Random.Range(-spawnRangeX, spawnRangeX),
                Random.Range(-spawnRangeY, spawnRangeY),
                fruitZ
            );

            GameObject fruit = Instantiate(prefab, pos, Random.rotation);
            fruit.transform.localScale = Vector3.one * Random.Range(1.5f, 3f);

            // Remove game scripts only - keep physics for bouncing
            Slicing slicing = fruit.GetComponent<Slicing>();
            if (slicing != null) Destroy(slicing);

            Bombing bombing = fruit.GetComponent<Bombing>();
            if (bombing != null) Destroy(bombing);

            // Add floating behavior (handles Rigidbody setup internally)
            FloatingFruit floater = fruit.AddComponent<FloatingFruit>();
            floater.boundaryX = spawnRangeX + 2f;
            floater.boundaryY = spawnRangeY + 2f;

            fruit.tag = "Untagged";
        }
    }
}
