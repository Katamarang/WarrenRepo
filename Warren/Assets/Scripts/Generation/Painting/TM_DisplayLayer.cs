using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using static TileType;

public class TM_DisplayLayer : TilemapLayer
{
    Vector2Int[] NEIGHBOURS = new Vector2Int[] {
        new Vector2Int(0, 0),
        new Vector2Int(1, 0),
        new Vector2Int(0, 1),
        new Vector2Int(1, 1)
    };

    Dictionary<Tuple<TileType, TileType, TileType, TileType>, Tile> neighboursToTile;


    [SerializeField] RuleTile tiles = new RuleTile();

    public override void Start()
    {
        base.Start();

        neighboursToTile = new()
        {
            {new (wall, wall, wall, wall), tiles.FULL_TILE}, // FULL
            {new (air, air, air, wall), tiles.OUTER_BOTTOM_RIGHT}, // OUTER_BOTTOM_RIGHT
            {new (air, air, wall, air), tiles.OUTER_BOTTOM_LEFT}, // OUTER_BOTTOM_LEFT
            {new (air, wall, air, air), tiles.OUTER_TOP_RIGHT}, // OUTER_TOP_RIGHT
            {new (wall, air, air, air), tiles.OUTER_TOP_LEFT}, // OUTER_TOP_LEFT
            {new (air, wall, air, wall), tiles.EDGE_RIGHT}, // EDGE_RIGHT
            {new (wall, air, wall, air), tiles.EDGE_LEFT}, // EDGE_LEFT
            {new (air, air, wall, wall), tiles.EDGE_BOTTOM}, // EDGE_BOTTOM
            {new (wall, wall, air, air), tiles.EDGE_TOP}, // EDGE_TOP
            {new (air, wall, wall, wall), tiles.INNER_BOTTOM_RIGHT}, // INNER_BOTTOM_RIGHT
            {new (wall, air, wall, wall), tiles.INNER_BOTTOM_LEFT}, // INNER_BOTTOM_LEFT
            {new (wall, wall, air, wall), tiles.INNER_TOP_RIGHT}, // INNER_TOP_RIGHT
            {new (wall, wall, wall, air), tiles.INNER_TOP_LEFT}, // INNER_TOP_LEFT
            {new (air, wall, wall, air), tiles.DUAL_UP_RIGHT}, // DUAL_UP_RIGHT
            {new (wall, air, air, wall), tiles.DUAL_DOWN_RIGHT}, // DUAL_DOWN_RIGHT
            {new (air, air, air, air), tiles.EMPTY} // EMPTY
        };
    }

    public override void PaintLayer(int[,] WorldGrid, int seed)
    {
        base.PaintLayer(WorldGrid, seed);

        for (int x = 0; x < WorldGrid.GetLength(0) - 1; x++)
        {
            for (int y = 0; y < WorldGrid.GetLength(1) - 1; y++)
            {
                // gets the position of the tile on the display grid
                SetDisplayTile(new(x, y));
            }
        }
    }

    private void SetDisplayTile(Vector2Int pos)
    {
        /*for (int i = 0; i < NEIGHBOURS.Length; i++)
        {
            Vector2Int newPos = pos + NEIGHBOURS[i];

            if (newPos.x <= 0 || newPos.x >= WORLDGRID.GetLength(0) - 1) { continue; }
            if (newPos.y <= 0 || newPos.y >= WORLDGRID.GetLength(1) - 1) { continue; }

        }*/

        tilemap.SetTile(new(pos.x, pos.y), CalculateDisplayTile(pos));
        
    }

    private TileType GetTileTypeAt(Vector2Int coords)
    {
        Vector2Int clampedCoords = new
            (
            Mathf.Clamp(coords.x, 0, WORLDGRID.GetLength(0)),
            Mathf.Clamp(coords.y, 0, WORLDGRID.GetLength(1))
            );
            

        return (TileType)WORLDGRID[clampedCoords.x, clampedCoords.y];
    }

    private Tile CalculateDisplayTile(Vector2Int coords)
    {
        // 4 neighbours
        TileType topRight = GetTileTypeAt(coords + NEIGHBOURS[3]);
        TileType topLeft = GetTileTypeAt(coords + NEIGHBOURS[1]);
        TileType botRight = GetTileTypeAt(coords + NEIGHBOURS[2]);
        TileType botLeft = GetTileTypeAt(coords + NEIGHBOURS[0]);

        Tuple<TileType, TileType, TileType, TileType> neighbourTuple = new(topLeft, topRight, botLeft, botRight);

        return neighboursToTile[neighbourTuple];
    }
}

[Serializable]
public struct RuleTile
{
    public Tile FULL_TILE;
    public Tile OUTER_BOTTOM_RIGHT;
    public Tile OUTER_BOTTOM_LEFT;
    public Tile OUTER_TOP_RIGHT;
    public Tile OUTER_TOP_LEFT;
    public Tile EDGE_RIGHT;
    public Tile EDGE_LEFT;
    public Tile EDGE_BOTTOM;
    public Tile EDGE_TOP;
    public Tile INNER_BOTTOM_RIGHT;
    public Tile INNER_BOTTOM_LEFT;
    public Tile INNER_TOP_RIGHT;
    public Tile INNER_TOP_LEFT;
    public Tile DUAL_UP_RIGHT;
    public Tile DUAL_DOWN_RIGHT;
    public Tile EMPTY;

}
