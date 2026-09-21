using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelPainter : MonoBehaviour
{
    [SerializeField] TilemapLayer[] TilemapLayers;

    public void PaintLevel(int[,] WORLDGRID)
    {
        foreach (var layer in TilemapLayers)
        {
            layer.PaintLayer(WORLDGRID);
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
