using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LootKeyInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] string keyId = "xuping_guard_room_key";
    [SerializeField] string prompt = "搜索";
    [SerializeField] string emptyPrompt = "箱子是空的";

    bool looted;

    public string Prompt
    {
        get
        {
            if (looted || PlayerInventory.HasKey(keyId))
                return emptyPrompt;
            return prompt;
        }
    }

    public bool CanInteract => !looted && !PlayerInventory.HasKey(keyId);

    void Awake()
    {
        SyncLootedState();
        InteractablePhysicsSetup.EnsureChestColliders(transform);
    }

    void OnEnable()
    {
        SyncLootedState();
        InteractablePhysicsSetup.EnsureChestColliders(transform);
    }

    void SyncLootedState()
    {
        if (PlayerInventory.HasKey(keyId))
            looted = true;
    }

    public void Interact(PlayerInteractionController player)
    {
        if (looted || PlayerInventory.HasKey(keyId))
            return;

        looted = true;
        PlayerInventory.AddKey(keyId);
    }
}
