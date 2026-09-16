using System.Collections.Generic;
using UnityEngine;

public class RemoveSmallRooms : MonoBehaviour 
{
    public void RemoveRooms(List<ProceduralRoom> rooms, int[,] map, int minSize) // removes rooms smaller than minSize, and fills them with fill
    {
        if (rooms.Count == 0) return;

        var roomCache = new List<ProceduralRoom>(rooms);
       
        foreach(var room in roomCache)
        {
            if (room.TilesInRoom.Count > minSize) continue;

            foreach (var tile in room.TilesInRoom)
            {
                map[tile.x, tile.y] = (int)TileType.wall;
            }

            rooms.Remove(room);
        }
    }
}
