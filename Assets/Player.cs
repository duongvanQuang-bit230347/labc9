using UnityEngine;

public class Player : MonoBehaviour
{
    public GameConfig config;

    int hp;

    void Start()
    {
        hp = config.playerHP;

        Debug.Log("HP = " + hp);
    }
}