using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class FloorSpawner : MonoBehaviour
{
    public Transform player;
    public GameObject floorPrefab;
    private float spawnDistance = 10f;

    private float floorWidth;
    private float lastSpawnX;

    void Start()
    {
        floorWidth = floorPrefab.GetComponent<SpriteRenderer>().bounds.size.x;
        lastSpawnX = transform.position.x;
    }

    void Update()
    {
        if (player.position.x > lastSpawnX - spawnDistance)
        {
            SpawnNewFloor();
        }
    }

    void SpawnNewFloor()
    {
        Vector3 spawnPosition = new Vector3(lastSpawnX + floorWidth, transform.position.y, transform.position.z);
        Instantiate(floorPrefab, spawnPosition, Quaternion.identity);
        lastSpawnX += floorWidth;
    }
}

