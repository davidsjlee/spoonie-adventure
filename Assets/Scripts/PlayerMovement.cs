using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 4f;
    [SerializeField] float edgePaddingPixels = 12f;

    // Website joystick: unityInstance.SendMessage("Player", "SetMoveDirection", direction).
    float externalDirection;
    float lockedY;
    Camera mainCamera;
    SpriteRenderer spriteRenderer;

    void Awake()
    {
        lockedY = transform.position.y;
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetMoveDirection(float direction)
    {
        externalDirection = Mathf.Clamp(direction, -1f, 1f);
    }

    void Update()
    {
        Vector3 position = transform.position;
        position.x += ReadDirection() * speed * Time.deltaTime;
        position.y = lockedY;
        position.x = ClampToViewport(position.x);
        transform.position = position;
    }

    float ReadDirection()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && (keyboard.leftArrowKey.isPressed || keyboard.rightArrowKey.isPressed))
        {
            float direction = 0f;
            if (keyboard.leftArrowKey.isPressed)
                direction -= 1f;
            if (keyboard.rightArrowKey.isPressed)
                direction += 1f;
            return direction;
        }

        return externalDirection;
    }

    float ClampToViewport(float x)
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
        if (mainCamera == null || !mainCamera.orthographic)
            return x;

        float halfViewWidth = mainCamera.orthographicSize * mainCamera.aspect;
        float halfSprite = spriteRenderer != null ? spriteRenderer.bounds.extents.x : 0.5f;
        float paddingWorld = Screen.width > 0
            ? edgePaddingPixels * (halfViewWidth * 2f) / Screen.width
            : 0f;

        float limit = halfViewWidth - halfSprite - paddingWorld;
        if (limit < 0f)
            limit = 0f;

        float cameraX = mainCamera.transform.position.x;
        return Mathf.Clamp(x, cameraX - limit, cameraX + limit);
    }
}
