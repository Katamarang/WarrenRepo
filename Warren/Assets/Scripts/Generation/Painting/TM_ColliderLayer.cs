using UnityEngine;
using UnityEngine.Tilemaps;

public class TM_ColliderLayer : TilemapLayer
{
    [Header("Tilemap")]
    [SerializeField] Tile tile;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
    }

    public override void PaintLayer(int[,] WorldGrid, int seed) 
    {
        base.PaintLayer(WorldGrid, seed);

        for (int x = 0; x < WorldGrid.GetLength(0); x++)
        {
            for (int y = 0; y < WorldGrid.GetLength(1); y++)
            {
                SetTile(x, y);
            }
        }
    }

    private void SetTile(int x, int y)
    {
        Vector3Int pos = new(x, y);

        if (tilemap.GetTile(pos) != null) return;

        switch (WORLDGRID[pos.x, pos.y])
        {
            case (int)TileType.wall:
                tile.color = Color.white;
                tilemap.SetTile(pos, tile);
                break;

            case (int)TileType.air:
                tilemap.SetTile(pos, null);
                break;
        }
    }
}
