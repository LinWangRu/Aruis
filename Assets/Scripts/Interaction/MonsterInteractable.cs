using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MonsterInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] string monsterId = "spider_1";
    [SerializeField] string prompt = "攻击蜘蛛怪";
    [SerializeField] string needWeaponPrompt = "需要武器";
    [SerializeField] string requiredWeaponId = XupingParkItems.GuardWeapon;
    [SerializeField] Transform visualTarget;
    [SerializeField] Collider2D blocker;

    bool defeated;

    public string Prompt
    {
        get
        {
            if (defeated)
                return "";
            if (!PlayerInventory.HasItem(requiredWeaponId))
                return needWeaponPrompt;
            return prompt;
        }
    }

    public bool CanInteract => !defeated;

    void Awake()
    {
        if (visualTarget == null)
            visualTarget = transform;
        if (blocker == null)
            blocker = visualTarget.GetComponent<Collider2D>();
    }

    public void Interact(PlayerInteractionController player)
    {
        if (defeated || !PlayerInventory.HasItem(requiredWeaponId))
            return;

        defeated = true;
        HouseTRPuzzleTracker.RegisterDefeat(monsterId);
        if (blocker != null)
            blocker.enabled = false;
        if (visualTarget != null)
            visualTarget.gameObject.SetActive(false);
    }
}
