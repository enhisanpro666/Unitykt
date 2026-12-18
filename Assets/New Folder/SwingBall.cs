using UnityEngine;

public class SwingBall : MonoBehaviour
{
    public float force = 10f;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.AddForce(Vector2.right * force, ForceMode2D.Impulse);
    }
}
