using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private bool isGameOver = false;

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

        GameOverManager.Instance.ShowGameOver();
    }
}
