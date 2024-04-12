using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnvironmentGenerator : MonoBehaviour
{
    public List<GameObject> resourceGrass = new List<GameObject>(); // 草
    public List<GameObject> resourceGravel = new List<GameObject>(); // 石头
    public List<GameObject> resourceTree = new List<GameObject>(); // 树木、灌木
    public List<GameObject> resourceCactus = new List<GameObject>(); // 仙人掌
    public List<GameObject> resourceLithicalConstruction = new List<GameObject>(); // 石制结构

    private Tilemap tilemap;
    private List<Vector3> randomGroundTileWorldPos = new List<Vector3>(); // 获取可随机的地块位置
    private int resourcesGrassCount;
    private int resourcesGravelCount;
    private int resourcesTreeCount;

    void Start()
    {
        InitializeTileMap();
        InitializeResourcesCount();
        
        System.Random rm = new System.Random();
        GenerateGrass(rm);
        GenerateGravel(rm);
        GenerateCactus(rm);
    }

    void InitializeTileMap() // 保存地图的所有地块
    {
        tilemap = GetComponent<Tilemap>();
        Vector3Int tmOrg = tilemap.origin;
        Vector3Int tmSz = tilemap.size;

        for (int x = tmOrg.x; x < tmOrg.x + tmSz.x; x++)
        {
            for (int y = tmOrg.y; y < tmOrg.y + tmSz.y; y++)
            {
                // 如果地块上有东西，就不生成资源
                
                if (tilemap.GetTile(new Vector3Int(x, y, 0)) != null)
                {
                    Vector3 cellToWorldPos = tilemap.GetCellCenterWorld(new Vector3Int(x, y, 0));
                    randomGroundTileWorldPos.Add(cellToWorldPos);
                }
            }
        }
    }

    void InitializeResourcesCount()
    {
        resourcesGrassCount = resourceGrass.Count;
        resourcesGravelCount = resourceGravel.Count;
        resourcesTreeCount = resourceTree.Count;
    }

    void GenerateGrass(System.Random rm)
    {
        for (int i = 0; i < 150; i++)
        {
            if(randomGroundTileWorldPos.Count == 0) break;
            int aRandomTile = rm.Next(0, randomGroundTileWorldPos.Count); // 随机地块

            Vector3 spawnPos = randomGroundTileWorldPos[aRandomTile];
            int aRandomRes = rm.Next(0, resourcesGrassCount);
            GameObject spawnRes = resourceGrass[aRandomRes];
            // 设置生成的物体的父物体为当前物体
            Instantiate(spawnRes, spawnPos, Quaternion.identity, transform);

            randomGroundTileWorldPos.RemoveAt(aRandomTile);
        }
    }
    
    // 生成仙人掌
    void GenerateCactus(System.Random rm)
    {
        for (int i = 0; i < 100; i++)
        {
            if(randomGroundTileWorldPos.Count == 0) break;
            int aRandomTile = rm.Next(0, randomGroundTileWorldPos.Count);

            Vector3 spawnPos = randomGroundTileWorldPos[aRandomTile];
            int aRandomRes = rm.Next(0, resourceCactus.Count);
            GameObject spawnRes = resourceCactus[aRandomRes];
            Instantiate(spawnRes, spawnPos, Quaternion.identity, transform);

            randomGroundTileWorldPos.RemoveAt(aRandomTile);
        }
    }

    void GenerateGravel(System.Random rm)
    {
        for (int i = 0; i < 100; i++)
        {
            if(randomGroundTileWorldPos.Count == 0) break;
            int aRandomTile = rm.Next(0, randomGroundTileWorldPos.Count);

            Vector3 spawnPos = randomGroundTileWorldPos[aRandomTile];
            int aRandomRes = rm.Next(0, resourcesGravelCount);
            GameObject spawnRes = resourceGravel[aRandomRes];
            Instantiate(spawnRes, spawnPos, Quaternion.identity, transform);

            randomGroundTileWorldPos.RemoveAt(aRandomTile);
        }
    }

    void GenerateTree(System.Random rm)
    {
        for (int i = 0; i < 100; i++)
        {
            if(randomGroundTileWorldPos.Count == 0) break;
            int aRandomTile = rm.Next(0, randomGroundTileWorldPos.Count);

            Vector3 spawnPos = randomGroundTileWorldPos[aRandomTile];
            int aRandomRes = rm.Next(0, resourcesTreeCount);
            GameObject spawnRes = resourceTree[aRandomRes];
            Instantiate(spawnRes, spawnPos, Quaternion.identity, transform);

            randomGroundTileWorldPos.RemoveAt(aRandomTile);
        }
    }
    
    
}
