using System;
using System.ComponentModel;
using UnityEngine;

public class CAGenerator : MonoBehaviour
{
    // Algorithm that uses cellular automata to generate cave like structures.
    [Header("Cellular Automata")]
    [SerializeField, Range(0, 1)] float RandomTileArea;
    [SerializeField, Range(0, 1)] float RandomTileChance;
    [SerializeField] float Scale = 20f;
    [SerializeField] int NeighbourRequirement;
    [SerializeField] int Passes;

    int[,] gridCache;
    int[,] newCache;

    int seed;
    Vector3Int size;
    LevelGenerator levelGenerator;

    public int[,] StartGeneration(Vector3Int size, int seed, LevelGenerator generator)
    {
        this.size = size;
        this.seed = seed;
        levelGenerator = generator;

        gridCache = new int[size.x, size.y];
        newCache = new int[size.x, size.y];

        GenerateRandomTiles(); // uses perlin noise to generate random tiles
        SmoothGeneration(); // uses cellular automata to smooth the generated tiles

        return gridCache;
    }   

    public void GenerateRandomTiles()
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {

                Vector3Int localPos = new Vector3Int(x, y);

                float xCoord = (float)x / size.x * Scale + seed;
                float yCoord = (float)y / size.y * Scale + seed;

                bool tileChance = Mathf.PerlinNoise(xCoord, yCoord) < RandomTileArea;

                if (tileChance)
                {
                    gridCache[localPos.x, localPos.y] = UnityEngine.Random.value < RandomTileChance ?
                        (int)TileType.wall : (int)TileType.air;
                }
                // uses perlin noise to determine the tile type.
            }
        }
    }

    public void SmoothGeneration()
    {
        for (int i = 0; i < Passes; i++)
        {
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.x; y++)
                {
                    AdjustCell(new Vector3Int(x, y));
                }
            }
         
            gridCache = newCache;
            newCache = new int[size.x, size.y];
        }
    }

    private void AdjustCell(Vector3Int tile) // adjusts cell based on its neighbours.
    {
        int wallCount = 0;
        foreach (Vector3Int neighbour in levelGenerator.neighbours)
        {
            Vector3Int t = tile + neighbour;
            t = ClampValue(t);

            int getTile = gridCache[t.x, t.y];
            if (getTile == (int)TileType.air) // how many neighbours
            {
                wallCount++;
            }
        }

        //tile -= bounds.min;

        // if wallCount is greater than the requirement, make it air, if its less, make it wall, otherwise keep it the same.
        if (wallCount > NeighbourRequirement) { newCache[tile.x, tile.y] = (int)TileType.air; }
        else if (wallCount < NeighbourRequirement) { newCache[tile.x, tile.y] = (int)TileType.wall; }
        else { newCache[tile.x, tile.y] = gridCache[tile.x, tile.y]; }
    }

    private Vector3Int ClampValue(Vector3Int t)
    {
        return new Vector3Int
        ( 
            Mathf.Clamp(t.x, 0, size.x - 1), 
            Mathf.Clamp(t.y, 0, size.y - 1)
        );        
    }

}
