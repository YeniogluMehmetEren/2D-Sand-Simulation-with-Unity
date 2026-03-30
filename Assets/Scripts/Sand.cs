using UnityEngine;
using UnityEngine.Tilemaps;

public class Sand : ScriptableObject
{
    public Tilemap tilemap;
    public TileBase sandTileBase;
    Vector3Int sandLocation;

    public Sand(Vector3Int sandLocation)
    {
        this.sandLocation = sandLocation;
    }




    public void KumuDusur()
    {
        if (TileBase.Equals(sandLocation, sandLocation - Vector3Int.down))
        {
            if (TileBase.Equals(sandLocation, sandLocation - Vector3Int.down - Vector3Int.left))
            {
                if (TileBase.Equals(sandLocation, sandLocation - Vector3Int.down - Vector3Int.right))
                {

                }
                else
                {
                    // Alt sað bos ise alt soða koy
                    tilemap.SetTile(sandLocation, null);
                    sandLocation = sandLocation - Vector3Int.down - Vector3Int.right;
                    tilemap.SetTile(sandLocation, sandTileBase);
                }
            }
            else
            {
                // Alt sol bos ise alt sola koy
                tilemap.SetTile(sandLocation, null);
                sandLocation = sandLocation - Vector3Int.down - Vector3Int.left;
                tilemap.SetTile(sandLocation, sandTileBase);
            }
        }
        else
        {
            // Alti bos ise alta koy
            tilemap.SetTile(sandLocation, null);
            sandLocation = sandLocation - Vector3Int.down;
            tilemap.SetTile(sandLocation, sandTileBase);
        }
    }
}
