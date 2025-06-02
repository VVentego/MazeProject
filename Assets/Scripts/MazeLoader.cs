using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;

public class MazeLoader : MonoBehaviour
{
    private string baseUrl = "http://localhost/MazeWebservice/api/Maze/";
    public string wallTextureUrl = "http://localhost/MazeWebservice/api/images/BrickTexture.jpg";
    public string tileTextureUrl = "http://localhost/MazeWebservice/api/images/Grass-Seamless.jpg";

    public Texture2D wallTexture;
    public Texture2D tileTexture;

    void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput = false;
#endif

        StartCoroutine(LoadTextures());
    }

    public void SetMazeNameFromJS(string mazeName)
    {
        Debug.Log("Maze name from JS: " + mazeName);
        StartCoroutine(LoadMazeData(mazeName));
    }
    IEnumerator LoadTextures()
    {
        // Load wall texture
        UnityWebRequest wallRequest = UnityWebRequestTexture.GetTexture(wallTextureUrl);
        yield return wallRequest.SendWebRequest();

        if (wallRequest.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Failed to load wall texture: " + wallRequest.error);
            yield break;
        }
        wallTexture = DownloadHandlerTexture.GetContent(wallRequest);

        // Load tile texture
        UnityWebRequest tileRequest = UnityWebRequestTexture.GetTexture(tileTextureUrl);
        yield return tileRequest.SendWebRequest();

        if (tileRequest.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Failed to load tile texture: " + tileRequest.error);
            yield break;
        }
        tileTexture = DownloadHandlerTexture.GetContent(tileRequest);
#if UNITY_EDITOR
        SetMazeNameFromJS("Maze10x7");
#endif
    }

    private IEnumerator LoadMazeData(string mazeName)
    {
        string url = baseUrl + mazeName;
        UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Failed to load maze: " + request.error);
            yield break;
        }

        string json = request.downloadHandler.text;
        Maze maze = JsonConvert.DeserializeObject<Maze>(json);
        BuildMaze(maze);
    }

    private void BuildMaze(Maze maze)
    {
        foreach (MazeTile tile in maze.tiles)
        {
            Vector3 position = new Vector3(tile.ColumnIndex, 0, tile.RowIndex);
            GameObject tileObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tileObj.transform.position = position;

            MeshRenderer rend = tileObj.GetComponent<MeshRenderer>();
            Texture texture = (tile.TileType == "W") ? wallTexture : tileTexture;

            Material mobileMat = new Material(Shader.Find("Mobile/Diffuse"));
            mobileMat.mainTexture = texture;

            rend.material = mobileMat;
        }
    }
}

[System.Serializable]
public class Maze
{
    public string MazeName;
    public List<MazeTile> tiles;
    public DateTime CreatedAt { get; set; }

    public byte[]? RowVersion { get; set; }

    public ICollection<MazeTile> Tiles { get; set; }

    public ICollection<GameSession> Sessions { get; set; }
}

[System.Serializable]
public class MazeTile
{
    public int RowIndex { get; set; }

    public int ColumnIndex { get; set; }

    public string TileType { get; set; } // Only 'W' or 'T'

    public string MazeName { get; set; }

    public Maze Maze { get; set; }
}

[System.Serializable]
public class GameSession
{
    public string MazeName { get; set; }
    public Maze Maze { get; set; }

    public string PlayerName { get; set; }
    public Player Player { get; set; }
}

public class Player
{
    public string Name { get; set; }

    public DateTime CreatedAt { get; set; }

    public byte[] RowVersion { get; set; } // For concurrency

    public ICollection<GameSession> Sessions { get; set; }
}