using UnityEngine;

public class PinMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private bool active = false;
    public AudioSource popSound;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Activate()
    {
        active = true;
    }

    void FixedUpdate()
    {
        if (!active) return;
        rb.linearVelocity = Vector2.up * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Entity"))
        {
            if (popSound != null) popSound.Play();
            Destroy(other.gameObject);
        }
    }
}
