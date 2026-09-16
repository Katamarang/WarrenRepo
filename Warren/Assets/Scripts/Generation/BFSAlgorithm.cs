using System.Collections.Generic;
using Utils;
using UnityEngine;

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
                int newCost = costSoFar[current] + (int)Generator.GetTypeOfTile(next);
                if (!costSoFar.ContainsKey(next) || newCost < costSoFar[next])
                {
                    costSoFar[next] = newCost;
                    int priotity = newCost + Heuristic(end, next);

                    frontier.Enqueue(next, priotity);
                    cameFrom[next] = current;

                    Debug.DrawLine(new(current.x + 0.5f, current.y + 0.5f), new(next.x + 0.5f, next.y + 0.5f), Color.red, 3);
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
            Map[currentPath.x, currentPath.y] = (int)TileType.air;
        }

    }

    private void SearchValidNeighbours(Queue<Vector2Int> frontier, Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int current)
    {
        foreach (var next in Generator.GetNeighboursOfTile(current))
        {
            if (cameFrom.ContainsKey(next)) continue;

            frontier.Enqueue(next);
            cameFrom[next] = current;

            Debug.DrawLine(new(next.x + 0.5f, next.y + 0.5f), new(current.x + 0.5f, current.y + 0.5f), Color.red, 3);
        }
    }

    bool IsValidRoomCenter(ProceduralRoom currentRoom, Vector2Int currentTile)
    {
        foreach (ProceduralRoom room in Rooms)
        {
            // if this room is the current room
            if (room.Equals(currentRoom)) continue;

            // if the current room is already connected to this room
            if (currentRoom.Connections.Contains(room)) continue;

            // if the current tile is the center of a room
            if (room.CenterTile != currentTile) continue; 

            currentRoom.Connections.Add(room);
            room.Connections.Add(currentRoom);
            return true;
        }

        return false;
    }
}
