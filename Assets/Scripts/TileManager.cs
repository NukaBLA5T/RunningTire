using UnityEngine;
using System.Collections.Generic;

public class TileManager : MonoBehaviour
{
    public GameObject[] tilePrefabs;
    public float zSpawn = 0;
    public float tileLength = 30;
    public int numberOfTiles = 5;

    public Transform playerTransform;
    private List<GameObject> activeTiles = new List<GameObject>();

    void Start()
    {
        for(int i = 0; i < numberOfTiles; i++)
        {
            if(i == 0)
            {
                SpawnTile(0);
            }else
            {
                SpawnTile(Random.Range(0, tilePrefabs.Length));
                // SpawnTile(0);
            }
        }
    }

    void Update()
    {
        if(playerTransform.position.z - 35 > zSpawn - (numberOfTiles * tileLength))
        {
            SpawnTile(Random.Range(0, tilePrefabs.Length));
            // SpawnTile(0);
            DeleteTile();
        }
    }

    void SpawnTile(int tileIndex)
    {
        GameObject road = Instantiate(tilePrefabs[tileIndex],transform.forward * zSpawn,transform.rotation);
        activeTiles.Add(road);
        zSpawn += tileLength;
    }

    void DeleteTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}
