
using System.IO;
using UnityEngine;

public class HighScoreManager : MonoBehaviour
{
    public static HighScoreManager Instance;

    public int highScore;

    private string savePath;

    public class SaveData
    {
        public int highScore;
    }

    private void Awake()
    {
        Instance = this;

        savePath = Path.Combine(
            Application.persistentDataPath,
            "highscore.json"
        );

        LoadHighScore();
    }

    public void SaveHighScore(int newScore)
    {
        if (newScore > highScore)
        {
            highScore = newScore;

            SaveData data = new SaveData();
            data.highScore = highScore;

            string json = JsonUtility.ToJson(data, true);

            File.WriteAllText(savePath, json);

            Debug.Log("New high score saved: " + highScore);
        }
    }

    private void LoadHighScore()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);

            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data != null)
            {
                highScore = data.highScore;
            }
            else
            {
                highScore = 0;
            }
        }
        else
        {
            highScore = 0;
        }

        Debug.Log("High score loaded: " + highScore);
    }
}
