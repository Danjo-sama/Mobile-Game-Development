using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    
    public void LoadGame()
    {
        SceneManager.LoadScene("EndlessGame");
        Time.timeScale = 1f;
    }

}
