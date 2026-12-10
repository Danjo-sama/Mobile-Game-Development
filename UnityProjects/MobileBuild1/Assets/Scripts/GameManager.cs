using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public TMP_Text distanceText;
    public float distanceIncrease = 1f;
    public float speedIncrease = 1.5f;
    public float increaseInterval = 5f;

    private float distanceTravelled = 0f;
    public float scoreSet
    {
        get { return distanceTravelled; }
    }
    private float timeSinceLastIncrease = 0f;

    public GameObject gameOverScreen;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Update()
    {
        distanceTravelled += distanceIncrease * Time.deltaTime;
        timeSinceLastIncrease += Time.deltaTime;

        if (timeSinceLastIncrease >= increaseInterval)
        {
            distanceIncrease += speedIncrease;
            timeSinceLastIncrease = 0f;
        }

        distanceText.text = $"Distance: {Mathf.FloorToInt(distanceTravelled)}m";
    }

    public void GameOver()
    {
        int finalScore = Mathf.FloorToInt(scoreSet);
        HighScoreManager.Instance.SaveHighScore(finalScore);
        gameOverScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("EndlessGame");
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
