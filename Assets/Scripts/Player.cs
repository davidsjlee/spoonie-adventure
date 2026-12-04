using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] float speed = 6f;

    // Website joystick: unityInstance.SendMessage("Player", "SetMoveDirection", direction).
    float externalDirection;
    SpriteRenderer spriteRenderer;

    void Awake()
    {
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
        position.x = ClampToPlayfield(position.x);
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

    float ClampToPlayfield(float x)
    {
        float halfSprite = spriteRenderer != null ? spriteRenderer.bounds.extents.x : 0.5f;
        Bounds.GetCenterHorizontalRange(halfSprite, out float minX, out float maxX);
        return Mathf.Clamp(x, minX, maxX);
    }
}
