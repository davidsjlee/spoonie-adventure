using UnityEngine;
public enum SessionPhase { Playing, Resolving }
public class GameSession : MonoBehaviour
{
    public SessionPhase Phase { get; private set; } = SessionPhase.Playing;

    [SerializeField] int spoons = 12;

    int maxSpoons;

    public int Spoons => spoons;
    public float SpoonsFraction => maxSpoons == 0 ? 0f : (float)spoons / maxSpoons;

    void Awake()
    {
        maxSpoons = spoons;
    }

    public bool TrySpend(int cost)
    {
        if (Phase != SessionPhase.Playing || cost > spoons)
            return false;

        spoons -= cost;
        Debug.Log($"Spent {cost}. Spoons left: {spoons}");

        if (spoons == 0)
            BeginResolve();

        return true;
    }

    void BeginResolve()
    {
        Phase = SessionPhase.Resolving;
        Debug.Log("Day spent. Resolving.");
    }
}