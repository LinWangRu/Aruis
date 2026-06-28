public static class GuardRoomLootTracker
{
    public static int OpenedCount { get; private set; }

    public static void Reset() => OpenedCount = 0;

    public static void RegisterOpened() => OpenedCount++;
}
