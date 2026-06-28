using System;
using System.Collections.Generic;

public static class PlayerInventory
{
    public static event Action<string> ItemAcquired;
    public static event Action<string> KeyAcquired;

    static readonly HashSet<string> Keys = new HashSet<string>();
    static readonly HashSet<string> Items = new HashSet<string>();
    static readonly Dictionary<string, int> Stacks = new Dictionary<string, int>();
    static int silverCoins;

    public static int SilverCoins => silverCoins;

    public static bool HasKey(string keyId) => Keys.Contains(keyId);

    public static void AddKey(string keyId)
    {
        if (!Keys.Add(keyId))
            return;

        KeyAcquired?.Invoke(keyId);
    }

    public static int GetCount(string itemId)
    {
        if (Stacks.TryGetValue(itemId, out var count))
            return count;
        return Items.Contains(itemId) ? 1 : 0;
    }

    public static bool HasItem(string itemId) => GetCount(itemId) > 0;

    public static void AddItem(string itemId)
    {
        Items.Add(itemId);
        if (!Stacks.ContainsKey(itemId))
            Stacks[itemId] = 1;
        else if (Stacks[itemId] < 1)
            Stacks[itemId] = 1;

        ItemAcquired?.Invoke(itemId);
    }

    public static void AddStack(string itemId, int count)
    {
        if (count <= 0)
            return;

        Items.Add(itemId);
        Stacks.TryGetValue(itemId, out var current);
        Stacks[itemId] = current + count;
    }

    public static void AddSilver(int amount)
    {
        if (amount > 0)
            silverCoins += amount;
    }

    public static void ClearAll()
    {
        Keys.Clear();
        Items.Clear();
        Stacks.Clear();
        silverCoins = 0;
    }
}
