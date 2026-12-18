using UnityEngine;
using System.Collections;

public class Explosion : MonoBehaviour
{
    public float force = 10f;
    public float radius = 5f;
    public float duration = 0.5f;
    public LayerMask explosionLayers;
    public GameObject explosionSprite;

    void Start()
    {
        if (explosionSprite != null)
            explosionSprite.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Collider2D[] objects = Physics2D.OverlapCircleAll(
                transform.position, radius, explosionLayers);

            foreach (Collider2D obj in objects)
            {
                Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();

                if (rb != null)
                {
                    Vector2 direction = rb.position -
                        (Vector2)transform.position;

                    rb.AddForce(direction.normalized * force,
                        ForceMode2D.Impulse);
                }
            }

            StartCoroutine(ShowExplosion());
        }
    }

    IEnumerator ShowExplosion()
    {
        if (explosionSprite != null)
        {
            explosionSprite.SetActive(true);
            yield return new WaitForSeconds(duration);
            explosionSprite.SetActive(false);
        }
    }
}
