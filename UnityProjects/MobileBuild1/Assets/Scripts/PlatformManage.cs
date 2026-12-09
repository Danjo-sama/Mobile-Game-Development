
using UnityEngine;

public class PlatformManage : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Camera cam;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        Vector2 newPosition = rb.position +
            Vector2.left * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);

        float leftEdge = cam.ViewportToWorldPoint(
            new Vector3(0f, 0.5f, 10f)
        ).x;

        if (spriteRenderer.bounds.max.x < leftEdge)
        {
            Destroy(gameObject);
        }
    }
}
