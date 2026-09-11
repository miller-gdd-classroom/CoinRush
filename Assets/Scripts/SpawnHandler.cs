using UnityEngine;
using System.Collections.Generic;
public class SpawnHandler : MonoBehaviour
{
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>(); // serialized for visibility only
    [SerializeField] private List<GameObject> spawnedObjects = new List<GameObject>(); // serialized for visibility only
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinAmount = 5;
    [SerializeField] private float spawnPointRadius = 1.0f;

    void OnEnable()
    {
        GameTimer.OnChimed += SpawnCoins;
        GameManager.OnRestart += ClearBoard;
    }

    void OnDisable()
    {
        GameTimer.OnChimed -= SpawnCoins;
        GameManager.OnRestart -= ClearBoard;
    }
    void Start()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            spawnPoints.Add(transform.GetChild(i));
        }
    }

    private void SpawnCoins()
    {
        for (int i = 0; i < coinAmount; i++)
        {
            var spawnPointIndex = Random.Range(0, spawnPoints.Count);
            var go = Instantiate(coinPrefab, spawnPoints[spawnPointIndex].position, transform.rotation);
            var randPointX = Random.Range(-spawnPointRadius, spawnPointRadius);
            var randPointY = Random.Range(-spawnPointRadius, spawnPointRadius);
            var randPoint = new Vector3(randPointX, randPointY);
            var newPos = spawnPoints[spawnPointIndex].position + randPoint;
            go.transform.position = newPos;
            spawnedObjects.Add(go);
        }
    }

    private void ClearBoard()
    {
        foreach (var go in spawnedObjects)
        {
            Destroy(go);
        }
        spawnedObjects.Clear();
    }
}
