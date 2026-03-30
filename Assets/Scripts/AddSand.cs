using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class AddSand : MonoBehaviour
{
    public Tilemap tilemap;
    public TextMeshProUGUI textMeshPro;
    public TileBase tileBase;
    public Camera mainCamera;

    ArrayList sandLocations = new ArrayList();

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Paint();
        }

        if (Input.GetMouseButton(1))
        {
            Erase();
        }

        KumFizigi();
    }

    public void Paint()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector3 worldMousePosition = mainCamera.ScreenToWorldPoint(mousePosition);
        worldMousePosition.z = 0;
        Vector3Int cellPosition = tilemap.WorldToCell(worldMousePosition);
        tilemap.SetTile(cellPosition, tileBase);
        sandLocations.Add(cellPosition);
        /*tilemap.SetTile(cellPosition + Vector3Int.left, tileBase);
        tilemap.SetTile(cellPosition + Vector3Int.right, tileBase);
        tilemap.SetTile(cellPosition + Vector3Int.up, tileBase);
        tilemap.SetTile(cellPosition + Vector3Int.down, tileBase);*/
        
    }

    void Erase()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector3 worldMousePosition = mainCamera.ScreenToWorldPoint(mousePosition);
        worldMousePosition.z = 0;
        Vector3Int cellPosition = tilemap.WorldToCell(worldMousePosition);
        tilemap.SetTile(cellPosition, null);
        sandLocations.Remove(cellPosition);
        /*tilemap.SetTile(cellPosition + Vector3Int.left, null);
        tilemap.SetTile(cellPosition + Vector3Int.right, null);
        tilemap.SetTile(cellPosition + Vector3Int.up, null);
        tilemap.SetTile(cellPosition + Vector3Int.down, null);*/
    }

    public void KumFizigi()
    {
        for (int i = 0; i < sandLocations.Count; i++)
        {
            Vector3Int sandLocation = (Vector3Int)sandLocations[i];

            if (!(tilemap.HasTile(sandLocation + Vector3Int.down) && tilemap.HasTile(sandLocation + Vector3Int.down + Vector3Int.left) && tilemap.HasTile(sandLocation + Vector3Int.down + Vector3Int.right)))
            {
                KumuDusur(sandLocation);
            }
            else
            {

            }

            
        }
    }


    public void KumuDusur(Vector3Int sandLocation)
    {
        if (tileBase == tilemap.GetTile(sandLocation + Vector3Int.down))
        {
            if (tileBase == tilemap.GetTile(sandLocation + Vector3Int.down + Vector3Int.left))
            {
                if (tileBase == tilemap.GetTile(sandLocation + Vector3Int.down + Vector3Int.right))
                {

                }
                else
                {
                    // Alt sað bos ise alt soða koy
                    tilemap.SetTile(sandLocation, null);
                    sandLocations.Remove(sandLocation);
                    tilemap.SetTile(sandLocation + Vector3Int.down + Vector3Int.right, tileBase);
                    sandLocations.Add(sandLocation + Vector3Int.down + Vector3Int.right);
                }
            }
            else
            {
                // Alt sol bos ise alt sola koy
                tilemap.SetTile(sandLocation, null);
                sandLocations.Remove(sandLocation);
                tilemap.SetTile(sandLocation + Vector3Int.down + Vector3Int.left, tileBase);
                sandLocations.Add(sandLocation + Vector3Int.down + Vector3Int.left);
            }
        }
        else
        {
            // Alti bos ise alta koy
            tilemap.SetTile(sandLocation, null);
            sandLocations.Remove(sandLocation);
            tilemap.SetTile(sandLocation + Vector3Int.down, tileBase);
            sandLocations.Add(sandLocation + Vector3Int.down);
        }
    }

    
}
