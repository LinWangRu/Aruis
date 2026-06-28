using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LootPickupInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] string itemId = "house_tr_axe";
    [SerializeField] string prompt = "拾取沾血的斧头";
    [SerializeField] Transform visualTarget;

    bool taken;

    public string Prompt => taken ? "" : prompt;
    public bool CanInteract => !taken;

    public void Interact(PlayerInteractionController player)
    {
        if (taken)
            return;

        taken = true;
        PlayerInventory.AddItem(itemId);
        if (visualTarget != null)
            visualTarget.gameObject.SetActive(false);
    }
}
