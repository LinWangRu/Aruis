using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DestroyableObstacleInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] string requiredItemId = "house_bl_axe";
    [SerializeField] string prompt = "破坏倒塌的储物柜";
    [SerializeField] string needItemPrompt = "需要斧头";
    [SerializeField] string needMonsterPrompt = "需要先击倒蜘蛛怪";
    [SerializeField] string[] requiredDefeatedMonsterIds;
    [SerializeField] Transform visualTarget;
    [SerializeField] Collider2D blocker;

    bool destroyed;

    public Transform VisualRoot => visualTarget != null ? visualTarget : transform;

    bool MonstersDefeated => HouseTRPuzzleTracker.AreAllDefeated(requiredDefeatedMonsterIds);

    public string Prompt
    {
        get
        {
            if (destroyed)
                return "";
            if (!AxeToolUtility.HasAxe())
                return needItemPrompt;
            if (!MonstersDefeated)
                return needMonsterPrompt;
            return prompt;
        }
    }

    public bool CanInteract =>
        !destroyed && AxeToolUtility.HasAxe() && MonstersDefeated;

    void Awake()
    {
        if (visualTarget == null)
            visualTarget = transform.parent != null ? transform.parent : transform;

        if (blocker == null && visualTarget != null)
            blocker = DestroyableObstacleSetup.FindSolidCollider(visualTarget);

        EnsureInteractTrigger();
    }

    public void ApplyConfiguration(
        Transform visual,
        Collider2D solidBlocker,
        string promptText,
        string needAxePrompt,
        string itemId,
        string[] monsterIds)
    {
        visualTarget = visual;
        blocker = solidBlocker;
        prompt = promptText;
        needItemPrompt = needAxePrompt;
        requiredItemId = itemId;
        requiredDefeatedMonsterIds = monsterIds;
        EnsureInteractTrigger();
    }

    public void RefreshSetup()
    {
        if (destroyed)
            return;

        if (visualTarget == null)
            visualTarget = transform.parent != null ? transform.parent : transform;

        if (blocker == null && visualTarget != null)
            blocker = DestroyableObstacleSetup.FindSolidCollider(visualTarget);

        EnsureInteractTrigger();
    }

    void EnsureInteractTrigger()
    {
        var trigger = GetComponent<Collider2D>();
        if (trigger != null && trigger.isTrigger)
            return;

        foreach (var col in GetComponents<Collider2D>())
        {
            if (col != null && col.isTrigger)
                return;
        }

        var box = gameObject.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
    }

    public void Interact(PlayerInteractionController player)
    {
        if (destroyed || !AxeToolUtility.HasAxe() || !MonstersDefeated)
            return;

        destroyed = true;

        if (blocker != null)
            blocker.enabled = false;

        if (visualTarget != null)
        {
            foreach (var col in visualTarget.GetComponentsInChildren<Collider2D>(true))
            {
                if (col != null && col != blocker)
                    col.enabled = false;
            }

            foreach (var sr in visualTarget.GetComponentsInChildren<SpriteRenderer>(true))
                sr.enabled = false;
        }

        foreach (var col in GetComponents<Collider2D>())
            col.enabled = false;

        enabled = false;
    }
}
