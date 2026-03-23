using UnityEngine;

public class JsonManager : MonoBehaviour
{
    string json;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.S))
        {
            PlayerData data = new PlayerData();
            data.level = 5;
            data.coin = 200;
            data.hp = 90;

            json = JsonUtility.ToJson(data);

            Debug.Log(json);
        }

        if(Input.GetKeyDown(KeyCode.L))
        {
            PlayerData loaded = JsonUtility.FromJson<PlayerData>(json);

            Debug.Log("Level = " + loaded.level);
        }
    }
}