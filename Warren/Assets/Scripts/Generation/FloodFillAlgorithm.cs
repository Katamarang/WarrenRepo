using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class FloodFillAlgorithm : MonoBehaviour
{
    List<ProceduralRoom> Rooms = new List<ProceduralRoom>();
    LevelGenerator Generator;

    private void Start()
    {
        Generator = GetComponent<LevelGenerator>();
    }

    public List<ProceduralRoom> FloodFill(int[,] map, TileType tileToSearch = TileType.air, bool displayDebug = false)
    {
        Rooms = new List<ProceduralRoom>();

        for (int x = 0; x < map.GetLength(0); x++)
        {
            for (int y = 0; y < map.GetLength(1); y++)
            {
                Vector2Int pos = new(x, y);

                if (map[x,y] == (int)tileToSearch && !ReachedTile(pos)) FillRoom(pos, displayDebug, tileToSearch);
            }
        }

        return Rooms;
    }

    private void FillRoom(Vector2Int start, bool displayDebug, TileType tileToSearch)
    {
        Queue<Vector2Int> frontier = new();
        List<Vector2Int> reached = new();            

        frontier.Enqueue(start);
        reached.Add(start);

        while (frontier.Count != 0)
        {
            var current = frontier.Dequeue();

            foreach (var next in Generator.GetNeighboursOfTile(current, tileToSearch))
            {
                if (!reached.Contains(next))
                {
                    frontier.Enqueue(next);
                    reached.Add(next);
                    if(displayDebug) Debug.DrawLine(new(next.x + 0.5f, next.y + 0.5f), new(current.x + 0.5f, current.y + 0.5f), Color.red, 10f);
                }
            }
        }

        Rooms.Add(new(reached));
    }

    private bool ReachedTile(Vector2Int tile)
    {
        foreach (var room in Rooms)
        {
            if (room.TilesInRoom.Contains(tile)) return true;
        }
        return false;
    }
}
