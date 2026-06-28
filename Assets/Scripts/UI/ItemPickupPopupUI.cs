using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPickupPopupUI : MonoBehaviour
{
    const float DisplaySeconds = 3f;

    static ItemPickupPopupUI instance;

    RectTransform panel;
    Image iconImage;
    Coroutine hideRoutine;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        EnsureInstance();
    }

    public static ItemPickupPopupUI EnsureInstance()
    {
        if (instance != null)
            return instance;

        instance = Object.FindObjectOfType<ItemPickupPopupUI>();
        if (instance != null)
            return instance;

        var canvasGo = new GameObject("ItemPickupPopupUI");
        Object.DontDestroyOnLoad(canvasGo);

        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasGo.AddComponent<GraphicRaycaster>();

        instance = canvasGo.AddComponent<ItemPickupPopupUI>();
        instance.BuildUi();
        return instance;
    }

    public static bool IsVisible => instance != null && instance.panel != null && instance.panel.gameObject.activeSelf;

    public static void ShowForItem(string itemId)
    {
        EnsureInstance().TryShow(itemId);
    }

    void BuildUi()
    {
        panel = new GameObject("Panel").AddComponent<RectTransform>();
        panel.SetParent(transform, false);
        panel.anchorMin = new Vector2(0.5f, 0.5f);
        panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.pivot = new Vector2(0.5f, 0.5f);
        panel.sizeDelta = new Vector2(260f, 260f);

        var bg = panel.gameObject.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.55f);
        bg.raycastTarget = false;

        var iconGo = new GameObject("Icon");
        iconGo.transform.SetParent(panel, false);
        var iconRect = iconGo.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.sizeDelta = new Vector2(180f, 180f);

        iconImage = iconGo.AddComponent<Image>();
        iconImage.preserveAspect = true;
        iconImage.raycastTarget = false;

        panel.gameObject.SetActive(false);
    }

    void OnEnable()
    {
        PlayerInventory.ItemAcquired += OnItemAcquired;
        PlayerInventory.KeyAcquired += OnItemAcquired;
    }

    void OnDisable()
    {
        PlayerInventory.ItemAcquired -= OnItemAcquired;
        PlayerInventory.KeyAcquired -= OnItemAcquired;
    }

    void OnItemAcquired(string itemId)
    {
        TryShow(itemId);
    }

    public void TryShow(string itemId)
    {
        if (!XupingParkItemVisuals.ShouldShowPopup(itemId))
            return;

        var sprite = XupingParkItemVisuals.GetIcon(itemId);
        if (sprite == null)
        {
            Debug.LogWarning("未找到道具图标: " + itemId);
            return;
        }

        Show(sprite);
    }

    public void Show(Sprite sprite)
    {
        if (panel == null)
            BuildUi();

        iconImage.sprite = sprite;
        iconImage.enabled = true;
        panel.gameObject.SetActive(true);

        if (hideRoutine != null)
            StopCoroutine(hideRoutine);

        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    IEnumerator HideAfterDelay()
    {
        var elapsed = 0f;
        while (elapsed < DisplaySeconds)
        {
            if (Input.GetMouseButtonDown(0))
                break;

            elapsed += Time.deltaTime;
            yield return null;
        }

        panel.gameObject.SetActive(false);
        hideRoutine = null;
    }
}
