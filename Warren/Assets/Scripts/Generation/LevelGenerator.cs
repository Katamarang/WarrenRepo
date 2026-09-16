using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using static UnityEditor.PlayerSettings;

public class LevelGenerator : MonoBehaviour
{
    // per level script. Handles level generation. Painting the level will be moved to a seperate script later on.

    public int[,] WORLDGRID { get; private set; }
    [SerializeField] Vector3Int LevelSize; // the size of the level

    [Header("Seed")]
    public int SEED;
    [SerializeField] bool RandomSeed;

    [SerializeField] bool OverwriteCurrent = true;

    [Header("Corrdiors")]
    [SerializeField, Tooltip("How large a room needs to be before it can have multiple corridors")] int corridorThreshold;
    [SerializeField] int minRoomSize;
    List<ProceduralRoom> debugRooms;

    [Header("Tilemap")]
    [SerializeField] Tilemap Tilemap;
    [SerializeField] Tile tile;

    public bool DEBUG;

    CAGenerator Biome;
    BFSAlgorithm BFSAlgorithm;
    FloodFillAlgorithm FloodFill;
    RemoveSmallRooms RemoveSmallRooms;
    PlacePresetRooms PrefabRooms;
    List<PremadeRoom> RoomsToPaint;

    private void Awake()
    {
        neighbours = new Vector2Int[]
        {
            new(1,0),
            new(0,1),
            new(-1,0),
            new(0,-1),
        };
}

    private void Start()
    {
        Biome = GetComponent<CAGenerator>();
        PrefabRooms = GetComponent<PlacePresetRooms>();
        BFSAlgorithm = GetComponent<BFSAlgorithm>();
        FloodFill = GetComponent<FloodFillAlgorithm>();
        RemoveSmallRooms = GetComponent<RemoveSmallRooms>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X)) // debug key to generate level
        {
            GenerateLevel();
        }
    }

    [ContextMenu("Generate Level")]
    public void GenerateLevel()
    {
        WORLDGRID = new int[LevelSize.x, LevelSize.y];

        if (OverwriteCurrent) ResetLevel();

        RoomsToPaint = new List<PremadeRoom>();

        /*foreach (PremadeRoom room in PrefabRooms.PlaceRooms(WORLDGRID))
        {
            RoomsToPaint.Add(room);
        }*/

        SEED = RandomSeed? UnityEngine.Random.Range(1,999) : SEED; //generates a seed if randomseed is true

        MergeGridToWorldGrid(Biome.StartGeneration(new(Vector3Int.zero, LevelSize), SEED, this));

        RemoveSmallRooms.RemoveRooms(FloodFill.FloodFill(WORLDGRID), WORLDGRID, minRoomSize);

        debugRooms = FloodFill.FloodFill(WORLDGRID);
        BFSAlgorithm.CreateBFSAlgorithm(FloodFill.FloodFill(WORLDGRID), WORLDGRID);

        PaintLevel();
    }

    void MergeGridToWorldGrid(int[,] grid)
    {
        for (int x = 0;  x < grid.GetLength(0); x++)
        {
            for(int y = 0; y < grid.GetLength(1); y++)
            {
                //if (WORLDGRID[x, y] == (int)TileType.air) continue;
                WORLDGRID[x, y] = grid[x, y];
            }
        }
    }

    // TO DO
    // Painting levels

    private void PaintLevel() // will move to a seperate script later
    {     
        for (int x = 0; x < LevelSize.x; x++)
        {
            for (int y = 0; y < LevelSize.y; y++)
            {
                Vector3Int pos = new(x, y);

                if (Tilemap.GetTile(pos) != null) continue;

                switch (WORLDGRID[pos.x, pos.y])
                {
                    case (int)TileType.wall:
                        tile.color = Color.white;
                        Tilemap.SetTile(pos, tile);
                        break;

                    case (int)TileType.corridor:
                        tile.color = Color.darkGray;
                        Tilemap.SetTile(pos, tile);
                        break;

                    case (int)TileType.air:
                        Tilemap.SetTile(pos, null);
                        break;
                }
            }
        }
    }

    void ResetLevel()
    {
        foreach (Transform t in transform)
        {
            t.GetComponent<Tilemap>().ClearAllTiles();
        }
    }

    public List<Vector2Int> GetNeighboursOfTile(Vector2Int tile, TileType searchedTile = TileType.none)
    {
        List<Vector2Int> n = new();

        foreach (var neighbour in neighbours)
        {
            int posX = Mathf.Clamp(tile.x + neighbour.x, 0, WORLDGRID.GetLength(0)-1);
            int posY = Mathf.Clamp(tile.y + neighbour.y, 0, WORLDGRID.GetLength(1)-1);

            if ((!n.Contains(neighbour)) &&
                (searchedTile == TileType.none || WORLDGRID[posX, posY] == (int)searchedTile))
            {
                n.Add(new(posX, posY));
            }
        }

        return n;
    }

    public TileType GetTypeOfTile(Vector2Int tile)
    {
        return (TileType)WORLDGRID[tile.x, tile.y];
    }

    private void OnDrawGizmos()
    {
        if (!DEBUG) return;
        if (debugRooms.Count == 0) return;

        foreach (var room in debugRooms)
        {
            Gizmos.color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
            foreach (Vector2 tile in room.TilesInRoom)
            {
                Gizmos.DrawCube(new(tile.x + 0.5f, tile.y + 0.5f), Vector3.one);
            }

            Gizmos.color = Color.red;
            Gizmos.DrawCube(new(room.CenterTile.x + 0.5f, room.CenterTile.y + 0.5f), Vector3.one);
        }
    }

    public Vector2Int[] neighbours { get; private set; }
}

public struct ProceduralRoom
{
    public List<Vector2Int> TilesInRoom;
    public Vector2Int CenterTile;
    
    // corridors
    public List<ProceduralRoom> Connections;
    public int AmountOfCorridors;

    public ProceduralRoom(List<Vector2Int> tilesInRoom)
    {
        TilesInRoom = tilesInRoom;
        CenterTile = GetRoomCenter(tilesInRoom);
        AmountOfCorridors = CorridorAmount(tilesInRoom.Count);
        Connections = new List<ProceduralRoom>();


        Vector2Int GetRoomCenter(List<Vector2Int> room)
        {
            int x = 0, y = 0;
            foreach (var p in room)
            {
                x += p.x;
                y += p.y;
            }
            return new Vector2Int(x / room.Count, y / room.Count);
        }

        int CorridorAmount(int roomSize)
        {
            // shouldn't be magic numbers but I don't know how to fix that
            /*if (roomSize < 15) return 1;
            else if (roomSize >= 15) return 2;
            else if (roomSize >= 30) return 3;*/
            
            return 1;
        }
    }

   
}

public enum TileType
{
    air,
    wall,
    corridor,
    none
}
