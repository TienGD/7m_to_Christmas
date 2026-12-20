using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;

    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float exhaustedSpeed = 2f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Move(Vector2 direction, float speed)
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    public void Stop()
    {
        rb.linearVelocity = Vector2.zero;
    }
}