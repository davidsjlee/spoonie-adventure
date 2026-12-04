using UnityEngine;

/// <summary>
/// Fixed playfield for a 320×480 view on the main camera (orthographic size 5).
/// Scene objects are placed to these edges. Wider screens do not grow the field.
/// </summary>
public static class Bounds
{
    public const float HalfWidth = 10f / 3f;
    public const float HalfHeight = 5f;
    public const float EdgePadding = 0.25f;

    public static float Top => HalfHeight;
    public static float Bottom => -HalfHeight;

    public static void GetHorizontalRange(float inset, out float minX, out float maxX)
    {
        minX = -HalfWidth + inset;
        maxX = HalfWidth - inset;
        if (minX > maxX)
            minX = maxX = 0f;
    }

    /// <summary>Horizontal range for a character's transform position (sprite center).</summary>
    public static void GetCenterHorizontalRange(float halfWidth, out float minX, out float maxX)
    {
        GetHorizontalRange(halfWidth + EdgePadding, out minX, out maxX);
    }
}
