using UnityEngine;
using System.IO;

public class SaveSystem : MonoBehaviour
{
    string path;

    void Start()
    {
        path = Application.persistentDataPath + "/save.json";

        Debug.Log("SAVE PATH = " + path);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.S))
        {
            SaveGame();
        }

        if(Input.GetKeyDown(KeyCode.L))
        {
            LoadGame();
        }
    }

    void SaveGame()
    {
        PlayerData data = new PlayerData();

        data.level = 10;
        data.coin = 500;
        data.hp = 80;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(path, json);

        Debug.Log("GAME SAVED");
    }

    void LoadGame()
    {
        if(File.Exists(path))
        {
            string json = File.ReadAllText(path);

            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            Debug.Log("LEVEL = " + data.level);
        }
        else
        {
            Debug.Log("NO SAVE FILE");
        }
    }
}