using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUI : MonoBehaviour
{
    public void StartGame()
    {
        DataHolder.selectedLevel = 3;

        SceneManager.LoadScene("Game");
    }
}