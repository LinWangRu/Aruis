using System.Collections.Generic;

public static class HouseTRPuzzleTracker
{
    static readonly HashSet<string> DefeatedIds = new HashSet<string>();

    public static void Reset() => DefeatedIds.Clear();

    public static void RegisterDefeat(string monsterId) => DefeatedIds.Add(monsterId);

    public static bool IsDefeated(string monsterId) => DefeatedIds.Contains(monsterId);

    public static bool AreAllDefeated(string[] ids)
    {
        if (ids == null || ids.Length == 0)
            return true;

        foreach (var id in ids)
        {
            if (!DefeatedIds.Contains(id))
                return false;
        }

        return true;
    }
}
