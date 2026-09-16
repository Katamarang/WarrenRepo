using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using JetBrains.Annotations;

public class PlacePresetRooms : MonoBehaviour
{
    [SerializeField] PremadeRoom[] PresetRooms;
    [SerializeField] string EntranceRoom;
    [SerializeField] string ArtefactRoom;

    Vector3Int artefactSpawnPoint;
    [SerializeField] Tilemap Floormap;
    [SerializeField] Tilemap Wallmap;
    int[,] WorldGrid;

    public PremadeRoom[] PlaceRooms(int[,] worldGrid)
    {
        // foreach room in preset rooms
        // Get available area
        // Carve out area to be drawn to later

        foreach (PremadeRoom room in PresetRooms)
        {
            GameObject roomToSpawn = room.RoomToSpawn;
            // chooses spawn area from list
            Vector3Int spawn = room.SpawnAreas[UnityEngine.Random.Range(0, room.SpawnAreas.Count)];

            for (int x = 0; x < room.RawSize.x; x++)
            {
                for (int y = 0; y < room.RawSize.y; y++)
                {
                    worldGrid[spawn.x + x, spawn.y + y] = (int)TileType.air;
                }
            }
            
            
        }

        return PresetRooms;
    }
}

[CreateAssetMenu(fileName = "New Room", menuName = "Scriptable Objects/ Premade Room")]
public class PremadeRoom : ScriptableObject
{
    public string RoomName;
    [Tooltip("The raw size of the room when in the int array")]
    public Vector2 RawSize;

    [Tooltip("The room to be copied when painting")]
    public GameObject RoomToSpawn;

    public List<Vector3Int> SpawnAreas = new List<Vector3Int>();
}
