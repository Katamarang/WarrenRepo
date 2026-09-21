using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;
using static UnityEditor.PlayerSettings;

public class DetailPainter : TilemapLayer
{
    [SerializeField] DetailLayer[] DetailLayers;
    Tilemap BaseLayer;

    public override void Start()
    {
        BaseLayer = GetComponentInChildren<Tilemap>();
    }

    public override void PaintLayer(int[,] worldgrid)
    {
        for (int i = 0; i < DetailLayers.Length; i++)
        {
            Tilemap tilemap = GetOrCreateLayer(i);
            DetailLayer layerSettings = DetailLayers[i];

            int seed = 0;

            for (int x = 0; x < worldgrid.GetLength(0); x++)
            {
                for (int y = 0; y < worldgrid.GetLength(1); y++)
                {

                    float xCoord = (float)x / worldgrid.GetLength(0) * layerSettings.scale + seed;
                    float yCoord = (float)y / worldgrid.GetLength(1) * layerSettings.scale + seed;

                    //gridCache[localPos.x, localPos.y] = Mathf.PerlinNoise(xCoord, yCoord)
                        //< RandomTileChance ? (int)TileType.wall : (int)TileType.air; // uses perlin noise to determine the tile type.



                }
            }
        }
    }

    private Tilemap GetOrCreateLayer(int index)
    {
        if (index == 0) return BaseLayer;

        Tilemap tilemap = Instantiate(BaseLayer, transform);
        tilemap.GetComponent<TilemapRenderer>().sortingOrder = index;
        return tilemap;
    }

    public override void ResetLayer()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if (i == 0) { transform.GetComponentInChildren<Tilemap>().ClearAllTiles(); continue; }
                       
            Destroy(transform.GetChild(i).gameObject);
        }
    }
}

[Serializable]
public struct DetailLayer
{
    public float scale;
}
