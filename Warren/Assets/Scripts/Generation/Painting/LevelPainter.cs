using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelPainter : MonoBehaviour
{
    [SerializeField] TilemapLayer[] TilemapLayers;

    public void PaintLevel(int[,] WORLDGRID, int seed)
    {
        foreach (var layer in TilemapLayers)
        {
            layer.PaintLayer(WORLDGRID, seed);
        }
    }

    public void ResetLevel()
    {
        foreach(var layer in TilemapLayers)
        {
            layer.ResetLayer();
        }
    }
    
}
