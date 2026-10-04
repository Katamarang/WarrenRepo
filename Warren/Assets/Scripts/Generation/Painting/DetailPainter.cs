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

    public override void PaintLayer(int[,] worldgrid, int seed)
    {
        for (int i = 0; i < DetailLayers.Length; i++)
        {
            Tilemap tilemap = GetOrCreateLayer(i);
            DetailLayer layerSettings = DetailLayers[i];
            int seedOffset = UnityEngine.Random.Range(0, 999);
            
            PaintDetailLayer(worldgrid, tilemap, layerSettings, seed + seedOffset);
        }
    }

    private void PaintDetailLayer(int[,] worldgrid, Tilemap tilemap, DetailLayer layerSettings, int seed)
    {
        for (int x = 0; x < worldgrid.GetLength(0); x++)
        {
            for (int y = 0; y < worldgrid.GetLength(1); y++)
            {

                float xCoord = (float)x / worldgrid.GetLength(0) * layerSettings.PerlinNoiseScale + seed;
                float yCoord = (float)y / worldgrid.GetLength(1) * layerSettings.PerlinNoiseScale + seed;

                bool createTile = Mathf.PerlinNoise(xCoord, yCoord) < layerSettings.RandomTileChance;
                if (createTile)
                {
                    tilemap.SetTile(new(x, y), GetRandomTile(layerSettings));
                }
            }
        }
    }

    private Tile GetRandomTile(DetailLayer layerSettings)
    {
        return layerSettings.TilesToPlace[UnityEngine.Random.Range(0, layerSettings.TilesToPlace.Length)];
    }

    private Tilemap GetOrCreateLayer(int index)
    {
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
    public float PerlinNoiseScale;
    [Range(0,1)] public float RandomTileChance;

    public Tile[] TilesToPlace;
}
