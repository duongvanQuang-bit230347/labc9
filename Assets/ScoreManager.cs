using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    int score = 0;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            score += 10;

            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();

            Debug.Log("Saved HighScore = " + score);
        }

        if(Input.GetKeyDown(KeyCode.L))
        {
            int highScore = PlayerPrefs.GetInt("HighScore", 0);

            Debug.Log("Loaded HighScore = " + highScore);
        }
    }
}