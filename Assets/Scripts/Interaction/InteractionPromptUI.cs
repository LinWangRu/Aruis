using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 跨场景保留的 [F] 交互提示；避免每场景 InteractionUI 绑定到会被销毁的本地 Player。
/// </summary>
public class InteractionPromptUI : MonoBehaviour
{
    const int SortOrder = 500;

    static InteractionPromptUI instance;

    [SerializeField] TextMeshProUGUI promptText;

    PlayerInteractionController player;

    public static void EnsureInstance(PlayerInteractionController controller)
    {
        if (instance == null)
        {
            instance = Object.FindObjectOfType<InteractionPromptUI>();
            if (instance == null)
                instance = CreateRuntimeUI();

            Object.DontDestroyOnLoad(instance.gameObject);

            var canvas = instance.GetComponent<Canvas>();
            if (canvas != null)
                canvas.sortingOrder = SortOrder;
        }

        if (controller != null)
            instance.player = controller;
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (promptText == null)
            promptText = GetComponentInChildren<TextMeshProUGUI>(true);

        ApplyChineseFont();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BindPlayer();
    }

    void BindPlayer()
    {
        var found = PlayerPlayBootstrap.FindPlayer();
        if (found != null)
            player = found.GetComponent<PlayerInteractionController>();
    }

    void ApplyChineseFont()
    {
        if (promptText == null)
            return;

        var font = ChineseUIFontBootstrap.GetFont();
        if (font != null)
            promptText.font = font;
    }

    public void SetPlayer(PlayerInteractionController controller)
    {
        player = controller;
    }

    void LateUpdate()
    {
        if (promptText == null)
            return;

        if (ItemPickupPopupUI.IsVisible)
        {
            promptText.gameObject.SetActive(false);
            return;
        }

        if (player == null)
            BindPlayer();

        if (player == null)
            return;

        var current = player.Current;
        if (current == null || string.IsNullOrEmpty(current.Prompt))
        {
            promptText.gameObject.SetActive(false);
            return;
        }

        promptText.gameObject.SetActive(true);
        promptText.text = current.CanInteract ? $"[F] {current.Prompt}" : current.Prompt;
    }

    static InteractionPromptUI CreateRuntimeUI()
    {
        var canvasGo = new GameObject("InteractionUI");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortOrder;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800f, 600f);

        canvasGo.AddComponent<GraphicRaycaster>();

        var textGo = new GameObject("Prompt");
        textGo.transform.SetParent(canvasGo.transform, false);

        var text = textGo.AddComponent<TextMeshProUGUI>();
        text.fontSize = 28f;
        text.alignment = TextAlignmentOptions.Bottom;
        text.color = Color.white;

        var rect = text.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = new Vector2(0f, 40f);
        rect.sizeDelta = new Vector2(600f, 60f);

        var ui = canvasGo.AddComponent<InteractionPromptUI>();
        ui.promptText = text;
        return ui;
    }
}
