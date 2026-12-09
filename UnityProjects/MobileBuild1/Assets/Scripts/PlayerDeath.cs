using UnityEngine;
using UnityEngine.SceneManagement;

<<<<<<< HEAD
public class PlayerDeath : MonoBehaviour
=======
public class PlayerCollision : MonoBehaviour
>>>>>>> 31cc2d108b480706d8560bfb52a2780dbb759bfe
{
    private bool isGameOver = false;
    public GameObject gameOverScreen;

<<<<<<< HEAD
=======

>>>>>>> 31cc2d108b480706d8560bfb52a2780dbb759bfe
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard") && !isGameOver)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        isGameOver = true;
        

        Destroy(gameObject);

        GameManager.instance.GameOver();
    }
}
