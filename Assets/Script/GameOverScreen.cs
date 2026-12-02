using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Builds a simple "You Lost" overlay with a Restart button at runtime and pauses the game.
public static class GameOverScreen
{
    private static GameObject current;

    public static void Show()
    {
        if (current != null) return;

        Time.timeScale = 0f;

        // Overlay canvas on top of everything.
        current = new GameObject("GameOverCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = current.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = current.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Dim background.
        GameObject dim = CreateUI("Dim", current.transform);
        Stretch(dim.GetComponent<RectTransform>());
        dim.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);

        // "You Lost" text.
        GameObject title = CreateUI("Title", current.transform);
        RectTransform titleRect = title.GetComponent<RectTransform>();
        titleRect.sizeDelta = new Vector2(800, 200);
        titleRect.anchoredPosition = new Vector2(0, 80);
        TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
        titleText.text = "You Lost";
        titleText.fontSize = 120;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = Color.white;

        // Restart button.
        GameObject buttonGO = CreateUI("RestartButton", current.transform);
        RectTransform buttonRect = buttonGO.GetComponent<RectTransform>();
        buttonRect.sizeDelta = new Vector2(360, 110);
        buttonRect.anchoredPosition = new Vector2(0, -100);
        buttonGO.AddComponent<Image>().color = new Color(0.95f, 0.75f, 0.2f);
        Button button = buttonGO.AddComponent<Button>();
        button.onClick.AddListener(Restart);

        GameObject label = CreateUI("Label", buttonGO.transform);
        Stretch(label.GetComponent<RectTransform>());
        TextMeshProUGUI labelText = label.AddComponent<TextMeshProUGUI>();
        labelText.text = "Restart";
        labelText.fontSize = 60;
        labelText.alignment = TextAlignmentOptions.Center;
        labelText.color = Color.black;
    }

    private static void Restart()
    {
        Time.timeScale = 1f;
        current = null;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private static GameObject CreateUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
