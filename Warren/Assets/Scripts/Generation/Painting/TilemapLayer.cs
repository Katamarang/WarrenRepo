using UnityEngine;
using UnityEngine.Tilemaps;

public abstract class TilemapLayer : MonoBehaviour
{
    protected int[,] WORLDGRID;
    protected Tilemap tilemap;

    public virtual void Start()
    {
        tilemap = GetComponent<Tilemap>();
    }

    public virtual void PaintLayer(int[,] WorldGrid, int seed)
    {
        WORLDGRID = WorldGrid;
    }

    public virtual void ResetLayer()
    {
        tilemap.ClearAllTiles();
    }
}
