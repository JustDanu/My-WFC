using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;
using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Unity.EditorCoroutines.Editor;

public class WFCEditor : EditorWindow
{
    private Tilemap currentTileMap;
    private List<TileBase> tilesList;
    Tile tile2;

    Vector2Int startPos, length, startWFC, WFCLength;

    private WFCInOut inOut;

    private Vector2Int weightTile1;
    private Vector2Int weightTile2;

    

    [MenuItem("WFC/OpenWFC")]
    public static void ShowWindow()
    {
        GetWindow<WFCEditor>("OpenWFC");
    }

    void OnGUI()
    {
        GUILayout.Label("WFC Settings");

        currentTileMap = EditorGUILayout.ObjectField("Tilemap", currentTileMap, typeof(Tilemap), true) as Tilemap;
        
        startPos = EditorGUILayout.Vector2IntField("Start Position", startPos);
        length = EditorGUILayout.Vector2IntField("Length", length);

        startWFC = EditorGUILayout.Vector2IntField("WFC Position", startWFC);
        WFCLength = EditorGUILayout.Vector2IntField("WFC Length", WFCLength);

        weightTile1 = EditorGUILayout.Vector2IntField("Weight Tile 1", weightTile1);
        weightTile2 = EditorGUILayout.Vector2IntField("Weight Tile 2", weightTile2);

        EditorGUILayout.Space();
        inOut = new WFCInOut();

        if (GUILayout.Button("Start WFC"))
        {
            ExcecuteWFC();
        }
    }

    void ExcecuteWFC()
    {
        List<List<int>> readGrid = new();
        HashSet<int> possibleTiles = new();

        float endY = length.y + startPos.y;
        float endX = length.x + startPos.x;

        BoundsInt currentBounds = new BoundsInt(new Vector3Int(startPos.x, startPos.y), new Vector3Int(length.x, length.y, 1));
        TileBase[] tiles = currentTileMap.GetTilesBlock(currentBounds);
        tilesList = tiles.ToList().Distinct().ToList();

        foreach(var tile in tilesList)
        {
            //Debug.Log(tile.name);
        }

        for(int y = (int)startPos.y; y < endY; y++)
        {
            List<int> tempRow = new List<int>();
            for(int x = (int)startPos.x; x < endX; x++)
            {
                if(!currentTileMap.HasTile(new Vector3Int(x, y)))
                {
                    tempRow.Add(-1);
                    continue;
                }
                
                Tile currTile = (Tile)currentTileMap.GetTile(new Vector3Int(x, y));
                
                tempRow.Add(tilesList.IndexOf(currTile));
                possibleTiles.Add(tilesList.IndexOf(currTile));
                
            }
            readGrid.Add(new List<int>(tempRow));
        }

        string line = "";
        foreach(List<int> ints in readGrid)
        {
            foreach(int num in ints)
            {
                line += num + " ";
            }
            line += "\n";
        }
        Debug.Log(line);

        Dictionary<int, int> inputWeights = new Dictionary<int, int>();

        inputWeights.Add(weightTile1.x, weightTile1.y);
        inputWeights.Add(weightTile2.x, weightTile2.y);

        inOut.ReadInput(readGrid, inputWeights);

        Undo.RecordObject(currentTileMap, "TileMap update using WFC Algorithm");

        List<Vector2Int> positionOrder = new();
        DrawTiles(inOut.Excecute(WFCLength.x, WFCLength.y, possibleTiles, positionOrder), positionOrder);

        EditorUtility.SetDirty(currentTileMap);

        Debug.Log(inOut.RulesToString());

    }

    private void DrawTiles(List<List<int>> generated, List<Vector2Int> positionOrder)
    {
        //drawInOrder(generated, positionOrder);

        EditorCoroutineUtility.StartCoroutine(DrawInOrder(generated, positionOrder), this);

        //JustDraw(generated, positionOrder);

        /*
        string output = "";
        for(int y = 0; y < generated.Count; y++)
        {
            for(int x = 0; x < generated[y].Count; x++)
            {
                output += generated[y][x] + " ";

                if(generated[y][x] == -1) break;
                
                currentTileMap.SetTile(new Vector3Int(startWFC.x + x, startWFC.y + y), tilesList[generated[y][x]]);
            }
            output += "\n";
        }
        Debug.Log(output);
        */
    }

    IEnumerator DrawInOrder(List<List<int>> generated, List<Vector2Int> positionOrder)
    {
        positionOrder = positionOrder.Distinct().ToList();
        foreach(Vector2Int pos in positionOrder)
        {
            if(pos == new Vector2Int(-1, -1) || generated[pos.y][pos.x] == -1) continue;

            currentTileMap.SetTile(new Vector3Int(startWFC.x + pos.x, startWFC.y + pos.y), tilesList[generated[pos.y][pos.x]]);
            //Debug.Log(pos.x + " " + pos.y);

            //yield return new EditorWaitForSeconds(0.5f);
            yield return null;
        }
    }

    void JustDraw(List<List<int>> generated, List<Vector2Int> positionOrder)
    {
        foreach(Vector2Int pos in positionOrder)
        {
            currentTileMap.SetTile(new Vector3Int(startWFC.x + pos.x, startWFC.y + pos.y), tilesList[generated[pos.y][pos.x]]);
            //Debug.Log(pos.x + " " + pos.y);

            // yield return new EditorWaitForSeconds(0.5f);
            
        }
    }
}
