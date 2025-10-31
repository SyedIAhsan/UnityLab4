using UnityEngine;

public class NpcWander : MonoBehaviour
{
    public float moveSpeed = 0.5f;
    public float changeDirTime = 0.5f;

    private Vector2 currentDir;
    private Rigidbody2D rb;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        PickNewDirection();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            PickNewDirection();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = currentDir * moveSpeed;
    }

    void PickNewDirection()
    {
        float x = Random.Range(-1f, 1f);
        float y = Random.Range(-1f, 1f);
        Vector2 dir = new Vector2(x, y);

        if (dir.sqrMagnitude > 0.001f)
            dir = dir.normalized;
        else
            dir = Vector2.zero;

        currentDir = dir;
        timer = changeDirTime;
    }
}
