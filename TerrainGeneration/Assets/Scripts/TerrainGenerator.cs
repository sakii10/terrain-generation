using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    public int depth = 20;
    private int width = 256;
    private int height = 256;

    public float scale = 20f;

    public float offsetX = 100f;
    public float offsetY = 100f;

    Terrain terrain;

    void Start()
    {
        terrain = GetComponent<Terrain>();
        offsetX = Random.Range(0f, 9999f);
        offsetY = Random.Range(0f, 9999f);   
    }

    void Update()
    {
        terrain.terrainData = Generate(terrain.terrainData);
        offsetX += Time.deltaTime * 5f;
    }

    float getHeight(int x, int y)
    {
        float xPos = (float)x / width * scale + offsetX;
        float yPos = (float)y / height * scale + offsetY;
        return Mathf.PerlinNoise(xPos, yPos);
    }

    float[,] GenHeight()
    {
        float[,] heights = new float[width, height];
        for(int i = 0; i < width; i++)
        {
            for(int j = 0; j < height; j++)
            {
                heights[i, j] = getHeight(i, j);
            }
        }
        return heights;
    }

    TerrainData Generate(TerrainData data)
    {
        data.heightmapResolution = width + 1;
        data.size = new Vector3(width, depth, height);
        data.SetHeights(0, 0, GenHeight());
        return data;
    }
}
