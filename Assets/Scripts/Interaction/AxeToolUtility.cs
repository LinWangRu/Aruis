/// <summary>
/// 判断玩家是否持有可破坏障碍的斧头（左下屋 / 右上屋等变体 ID）。
/// </summary>
public static class AxeToolUtility
{
    public static bool HasAxe()
    {
        return PlayerInventory.HasItem(XupingParkItems.Axe)
            || PlayerInventory.HasItem("house_tr_axe");
    }
}
