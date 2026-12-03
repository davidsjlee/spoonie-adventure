using UnityEngine;
public enum SessionPhase { Playing, Resolving }
public class GameSession : MonoBehaviour
{
    public SessionPhase Phase { get; private set; } = SessionPhase.Playing;
    [SerializeField] int spoons = 12;
    void Update()
    {
        if (Phase != SessionPhase.Playing)
            return;
        // Read the one verb here. When the day is spent, call BeginResolve().
    }
    public bool TrySpend(int cost)
    {
        if (Phase != SessionPhase.Playing || cost > spoons)
            return false;
        spoons -= cost;
        if (spoons == 0)
            BeginResolve();
        return true;
    }
    void BeginResolve()
    {
        Phase = SessionPhase.Resolving;
        // Show the day's outcome, then start the next day and set Phase back to Playing.
    }
}