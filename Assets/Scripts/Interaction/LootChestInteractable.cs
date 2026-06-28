using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LootChestInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] string itemId = "house_bl_axe";
    [SerializeField] string prompt = "搜索箱子";
    [SerializeField] string emptyPrompt = "空的";
    [SerializeField] string needClearPrompt = "需要先清理房间";
    [SerializeField] string[] requiredDefeatedMonsterIds;

    bool looted;

    bool AreaCleared => HouseTRPuzzleTracker.AreAllDefeated(requiredDefeatedMonsterIds);

    public string Prompt
    {
        get
        {
            if (looted)
                return emptyPrompt;
            if (!AreaCleared)
                return needClearPrompt;
            return prompt;
        }
    }

    public bool CanInteract => !looted && AreaCleared;

    void Awake()
    {
        InteractablePhysicsSetup.EnsureChestColliders(transform);
    }

    void OnEnable()
    {
        InteractablePhysicsSetup.EnsureChestColliders(transform);
    }

    public void Interact(PlayerInteractionController player)
    {
        if (looted || !AreaCleared)
            return;

        looted = true;
        PlayerInventory.AddItem(itemId);
        ItemPickupPopupUI.ShowForItem(itemId);
    }
}
