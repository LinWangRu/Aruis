using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class SceneDoorInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] string prompt = "进入";
    [SerializeField] string targetSceneName;
    [SerializeField] Vector2 outdoorReturnPosition;
    [SerializeField] bool requiresKey;
    [SerializeField] string requiredKeyId = XupingParkItems.ParkGateKey;
    [SerializeField] string needKeyPrompt = "需要钥匙";
    [SerializeField] bool requiresItem;
    [SerializeField] string requiredItemId;
    [SerializeField] string needItemPrompt = "需要武器";

    public string Prompt
    {
        get
        {
            if (requiresKey && !PlayerInventory.HasKey(requiredKeyId))
                return needKeyPrompt;
            if (requiresItem && !PlayerInventory.HasItem(requiredItemId))
                return needItemPrompt;
            return prompt;
        }
    }

    public bool CanInteract => CanEnter();

    bool CanEnter()
    {
        if (requiresKey && !PlayerInventory.HasKey(requiredKeyId))
            return false;
        if (requiresItem && !PlayerInventory.HasItem(requiredItemId))
            return false;
        return !string.IsNullOrEmpty(targetSceneName);
    }

    public void Interact(PlayerInteractionController player)
    {
        if (!CanEnter())
            return;

        var currentScene = SceneManager.GetActiveScene().name;
        var goingOutdoor = targetSceneName.Contains("Outdoor");
        var fromOutdoor = currentScene.Contains("Outdoor");

        if (goingOutdoor && !fromOutdoor)
            SceneTransitionContext.PrepareOutdoorReturn(currentScene, outdoorReturnPosition);

        SceneManager.LoadScene(targetSceneName);
    }

    void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }
}
