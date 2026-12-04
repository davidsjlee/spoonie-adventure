using UnityEngine;

public class PillSpawner : MonoBehaviour
{
    [SerializeField] float spawnInterval = 1f;
    [SerializeField] Pill pillPrefab;
    [SerializeField] PointCounter counter;
    [SerializeField] Transform player;

    float timer = 0.4f;

    void Update()
    {
        if (pillPrefab == null || player == null)
            return;

        timer -= Time.deltaTime;
        if (timer > 0f)
            return;

        timer = Mathf.Max(0.05f, spawnInterval);
        Spawn();
    }

    void Spawn()
    {
        Pill pill = Instantiate(pillPrefab, transform);
        pill.Launch(player, counter);

        float radius = pill.Radius;
        SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
        float halfPlayer = playerSprite != null ? playerSprite.bounds.extents.x : 0.5f;
        Bounds.GetCenterHorizontalRange(halfPlayer, out float minX, out float maxX);
        pill.transform.position = new Vector3(Random.Range(minX, maxX), Bounds.Top + radius, 0f);
    }
}