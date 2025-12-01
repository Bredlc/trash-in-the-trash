using JetBrains.Annotations;
using UnityEngine;

public class wave : MonoBehaviour
{
    public bool destroyMode;
    public bool spawnMode;
    public bool hasSpawnedTrash;
    public int trashDestroyedCount = 0;

    public GameObject trashParent;
    public GameObject[] trashPrefabs;
    public Transform trashSpawner;
    public int numberOfTrash = 6;

    public Vector3 spawnAreaSize = new Vector3(20, 20, 0);

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "reachedendcheckpoint")
        {
            spawnMode = true;
            destroyMode = false;
            hasSpawnedTrash = false;
        }

        if (collision.gameObject.tag == "reachedstartcheckpoint")
        {
            destroyMode = true;
        }

        if (destroyMode == true)
        {
            if (collision.gameObject.tag == "trash")
            {
                Destroy(collision.gameObject);
                trashDestroyedCount++;
            }
        }
    }

    void Start()
    {
        spawnMode = false;    
    }

    void Update()
    {
        if (spawnMode == true && hasSpawnedTrash == false)
        {
            SpawnObjects();
            hasSpawnedTrash = true;
            spawnMode = false;
        }
    }

    void SpawnObjects()
    {
        for (int i = 0; i < numberOfTrash; i++)
        {
            Vector3 randomPosition = trashSpawner.position + new Vector3(Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2), Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2), 0);

            GameObject randomPrefab = trashPrefabs[Random.Range(0, trashPrefabs.Length)];
            GameObject spawnedTrash = Instantiate(randomPrefab, randomPosition, Quaternion.identity);
            spawnedTrash.transform.SetParent(trashParent.transform, false);
        }
    }
}
