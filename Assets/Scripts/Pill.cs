using UnityEngine;

public class Pill : MonoBehaviour
{
    [SerializeField] float fallSpeed = 4.375f;

    float radius;
    Transform player;
    SpriteRenderer playerRenderer;
    PointCounter counter;
    bool caught;

    public float Radius => radius;

    public void Launch(Transform player, PointCounter counter)
    {
        this.player = player;
        this.counter = counter;
        playerRenderer = player != null ? player.GetComponent<SpriteRenderer>() : null;

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        radius = spriteRenderer != null ? spriteRenderer.bounds.extents.x : 0.2f;
    }

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (TouchesPlayer())
        {
            Catch();
            return;
        }

        if (transform.position.y < Bounds.Bottom - radius)
            Destroy(gameObject);
    }

    bool TouchesPlayer()
    {
        if (playerRenderer == null)
            return false;

        UnityEngine.Bounds bounds = playerRenderer.bounds;
        Vector2 center = transform.position;
        float closestX = Mathf.Clamp(center.x, bounds.min.x, bounds.max.x);
        float closestY = Mathf.Clamp(center.y, bounds.min.y, bounds.max.y);
        float dx = center.x - closestX;
        float dy = center.y - closestY;
        return dx * dx + dy * dy <= radius * radius;
    }

    void Catch()
    {
        if (caught)
            return;

        caught = true;
        if (counter != null)
            counter.AddCatch();
        Destroy(gameObject);
    }
}
