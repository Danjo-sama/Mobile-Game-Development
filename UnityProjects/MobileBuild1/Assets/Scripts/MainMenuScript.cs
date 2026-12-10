using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuScript : MonoBehaviour
{
    public TMP_Text highScoreText;
    

    private void Start()
    {
        UpdateHighScoreDisplay();
    }

    public void UpdateHighScoreDisplay()
    {
        if (HighScoreManager.Instance != null)
        {
            highScoreText.text = "HighScore: " + HighScoreManager.Instance.highScore.ToString() + "m";
        }

    }
    public void LoadGame()
    {
        SceneManager.LoadScene("EndlessGame");
        Time.timeScale = 1f;
    }
}

