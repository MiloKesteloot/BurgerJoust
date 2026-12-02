using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Bottom-left HUD hint: a spear icon next to "SPACE". Built at runtime.
// Dims while the stab is on cooldown.
public static class SpearHint
{
    private static Image icon;
    private static TextMeshProUGUI label;

    private static readonly Color readyColor = Color.white;
    private static readonly Color cooldownColor = new Color(1f, 1f, 1f, 0.35f);

    public static void Show(Sprite spearSprite)
    {
        GameObject canvasGO = new GameObject("SpearHintCanvas", typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Container anchored to the bottom-left corner.
        GameObject root = new GameObject("SpearHint", typeof(RectTransform));
        root.transform.SetParent(canvasGO.transform, false);
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = rootRect.anchorMax = rootRect.pivot = Vector2.zero;
        rootRect.anchoredPosition = new Vector2(40, 40);
        rootRect.sizeDelta = new Vector2(320, 100);

        // Spear icon, tilted so the long thin sprite fits the box.
        GameObject iconGO = new GameObject("Icon", typeof(RectTransform));
        iconGO.transform.SetParent(root.transform, false);
        RectTransform iconRect = iconGO.GetComponent<RectTransform>();
        iconRect.anchorMin = iconRect.anchorMax = new Vector2(0f, 0.5f);
        iconRect.sizeDelta = new Vector2(100, 100);
        iconRect.anchoredPosition = new Vector2(50, 0);
        iconRect.localRotation = Quaternion.Euler(0f, 0f, -45f);
        icon = iconGO.AddComponent<Image>();
        icon.sprite = spearSprite;
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        // "SPACE" label.
        GameObject labelGO = new GameObject("Label", typeof(RectTransform));
        labelGO.transform.SetParent(root.transform, false);
        RectTransform labelRect = labelGO.GetComponent<RectTransform>();
        labelRect.anchorMin = labelRect.anchorMax = new Vector2(0f, 0.5f);
        labelRect.pivot = new Vector2(0f, 0.5f);
        labelRect.sizeDelta = new Vector2(220, 100);
        labelRect.anchoredPosition = new Vector2(110, 0);
        label = labelGO.AddComponent<TextMeshProUGUI>();
        label.text = "SPACE";
        label.fontSize = 56;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.color = readyColor;
        label.raycastTarget = false;
    }

    public static void SetReady(bool ready)
    {
        Color c = ready ? readyColor : cooldownColor;
        if (icon != null) icon.color = c;
        if (label != null) label.color = c;
    }
}
