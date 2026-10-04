using System.Collections.Generic;
using UnityEngine;
using Utils;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class BFSAlgorithm : MonoBehaviour
{
    List<ProceduralRoom> Rooms;
    int[,] Map;
    LevelGenerator Generator;

    private void Start()
    {
        Generator = GetComponent<LevelGenerator>();
    }

    public void CreateBFSAlgorithm(List<ProceduralRoom> rooms, int[,] map)
    {
        Rooms = rooms;
        Map = map;

        foreach (ProceduralRoom room in rooms)
        {
            // loops through each room and creates a path
            
            CreateAndTraverseMap(room);
            //await Awaitable.WaitForSecondsAsync(3);
        }
    }

    private void CreateAndTraverseMap(ProceduralRoom room)
    {
        // will loop through a room multiple times if it is large enough
        for (int i = 0; i < room.AmountOfCorridors; i++)
        {
            Vector2Int closestRoom = GetClosestRoom(room);

            TraversePath(room, CreatePath(room.CenterTile, closestRoom), closestRoom);
        }
    }

    private Vector2Int GetClosestRoom(ProceduralRoom currentRoom)
    {
        // Gets the clostest room

        Vector2Int startingTile = currentRoom.CenterTile;

        ProceduralRoom closest = Rooms[0];
        float bestDistance = (closest.CenterTile - startingTile).sqrMagnitude;

        foreach (ProceduralRoom room in Rooms)
        {
            if (room.Equals(currentRoom)) continue;

            // if the current room is already connected to this room
            if (currentRoom.Connections.Contains(room)) continue;

            float dist = (room.CenterTile - startingTile).sqrMagnitude;
            if (dist < bestDistance)
            {
                bestDistance = dist;
                closest = room;
            }
        }

        currentRoom.Connections.Add(closest);
        closest.Connections.Add(currentRoom);

        return closest.CenterTile;
    }

    private Dictionary<Vector2Int, Vector2Int> CreatePath(Vector2Int start, Vector2Int end)
    {

        PriorityQueue<Vector2Int, int> frontier = new PriorityQueue<Vector2Int, int>();
        frontier.Enqueue(start, 0);

        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        Dictionary<Vector2Int, int> costSoFar = new Dictionary<Vector2Int, int>();

        cameFrom[start] = start;
        costSoFar[start] = 0;

        while (frontier.Count > 0)
        {
            Vector2Int current = frontier.Dequeue();

            if (current == end) break;

            foreach (Vector2Int next in Generator.GetNeighboursOfTile(current))
            {
                int newCost = costSoFar[current] + (int)Generator.GetTypeOfTile(next) * 2;
                if (!costSoFar.ContainsKey(next) || newCost < costSoFar[next])
                {
                    costSoFar[next] = newCost;
                    int priotity = newCost + Heuristic(end, next);

                    frontier.Enqueue(next, priotity);
                    cameFrom[next] = current;
                }
            }
        }

        return cameFrom;
    }

    private int Heuristic(Vector2Int start, Vector2Int end)
    {

        return Mathf.Abs(start.x - end.x) + Mathf.Abs(start.y - end.y);
    }

    private void TraversePath(ProceduralRoom room, Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int currentPath)
    {
        while (currentPath != Vector2Int.zero && currentPath != room.CenterTile)
        {
            currentPath = cameFrom[currentPath];
            CarveSquare(currentPath);
        }

    }
    
    private void CarveSquare(Vector2Int startingTile)
    {
        foreach (Vector2Int dir in Square)
        {
            int posX = Mathf.Clamp(startingTile.x + dir.x, 0, Map.GetLength(0) - 1);
            int posY = Mathf.Clamp(startingTile.y + dir.y, 0, Map.GetLength(1) - 1);

            Map[posX, posY] = (int)TileType.air;
        }
    }

    Vector2Int[] Square = new Vector2Int[]
    {
        Vector2Int.zero,
        Vector2Int.right,
        Vector2Int.down,
        new Vector2Int(1,-1)
    };
}
