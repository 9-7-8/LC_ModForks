using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>v81 fork: the Glitched cartridge's "Insert URL" box in the game's terminal style (near-black panel, 2 px
/// orange border, the ship terminal's own font, a title over a rule, "Action : [KEY]" hints in the footer). It replaces
/// the original's IMGUI box, which used Unity's default skin and font. Same behaviour: type or paste (Ctrl+V) a URL,
/// Backspace deletes, Enter saves it (only if something was typed), Esc cancels.</summary>
internal class UrlInputPanel : MonoBehaviour
{
    static readonly Color Orange = new Color(1f, 0.42f, 0f, 1f);
    const int ShownChars = 64;   // a long URL shows its end, where the typing is

    static UrlInputPanel instance;
    TextMeshProUGUI title, line, footer;
    string typed = "";
    Action<string> onSave;
    Action onClose;
    int openedFrame;

    internal static bool IsOpen => instance != null && instance.gameObject.activeSelf;

    /// <summary>Opens the box with this text already in it. onSave gets the text on Enter; onClose runs on every close.</summary>
    internal static void Open(string start, Action<string> onSave, Action onClose)
    {
        if (instance == null) Build();
        var p = instance;
        p.typed = start ?? ""; p.onSave = onSave; p.onClose = onClose; p.openedFrame = Time.frameCount;
        p.gameObject.SetActive(true);
        p.ApplyFont();
        if (Keyboard.current != null) Keyboard.current.onTextInput += p.OnChar;
        p.Show();
    }

    internal static void Close()
    {
        if (!IsOpen) return;
        var p = instance;
        if (Keyboard.current != null) Keyboard.current.onTextInput -= p.OnChar;
        p.gameObject.SetActive(false);
        var done = p.onClose; p.onSave = null; p.onClose = null;
        done?.Invoke();
    }

    void OnChar(char c)
    {
        if (char.IsControl(c)) return;
        var kb = Keyboard.current;
        if (kb != null && (kb.ctrlKey.isPressed || kb.altKey.isPressed)) return;   // Ctrl+V and other shortcuts aren't text
        typed += c;
        Show();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
        if (kb.backspaceKey.wasPressedThisFrame && typed.Length > 0) { typed = typed.Substring(0, typed.Length - 1); Show(); }
        if (kb.ctrlKey.isPressed && kb.vKey.wasPressedThisFrame) { typed += (GUIUtility.systemCopyBuffer ?? "").Replace("\r", "").Replace("\n", ""); Show(); }
        if (Time.frameCount == openedFrame) return;
        if ((kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) && typed.Length > 0)
        {
            var save = onSave; var text = typed;
            Close();
            save?.Invoke(text);
        }
        else if (kb.escapeKey.wasPressedThisFrame) Close();
    }

    void Show()
    {
        title.text = "INSERT URL";
        string shown = typed.Length > ShownChars ? "..." + typed.Substring(typed.Length - ShownChars) : typed;
        line.text = "URL: " + shown + "_";   // the URL itself keeps its case (web addresses can depend on it)
        footer.text = "PASTE : [CTRL+V]     SAVE : [ENTER]     CANCEL : [ESC]";
    }

    void ApplyFont()
    {
        var f = UnityEngine.Object.FindObjectOfType<Terminal>()?.screenText?.textComponent?.font
            ?? Resources.FindObjectsOfTypeAll<Terminal>().Select(t => t != null ? t.screenText?.textComponent?.font : null).FirstOrDefault(x => x != null);
        if (f == null) return;
        foreach (var t in new[] { title, line, footer }) if (t.font != f) t.font = f;
    }

    void OnDestroy() { if (Keyboard.current != null) Keyboard.current.onTextInput -= OnChar; }

    static void Build()
    {
        var go = new GameObject("SellBodies.UrlInput");
        DontDestroyOnLoad(go);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 500;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = 0.5f;
        var p = go.AddComponent<UrlInputPanel>();
        // the black panel over the 3D view, then a 2 px orange frame drawn as four edges (a filled orange panel under a
        // see-through black one would tint the whole box orange)
        var inner = Panel(go.transform, "Inner", new Color(0, 0, 0, 0.88f), new Vector2(1000, 220));
        Edge(inner.transform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 2));   // top
        Edge(inner.transform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 2));   // bottom
        Edge(inner.transform, new Vector2(0, 0), new Vector2(0, 1), new Vector2(2, 0));   // left
        Edge(inner.transform, new Vector2(1, 0), new Vector2(1, 1), new Vector2(2, 0));   // right
        p.title = Text(inner.transform, "Title", 32, new Vector2(0, 74), new Vector2(940, 44));
        Panel(inner.transform, "Rule", Orange, new Vector2(940, 2)).GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 48);
        p.line = Text(inner.transform, "Line", 26, new Vector2(0, 6), new Vector2(940, 40));
        Panel(inner.transform, "Rule2", Orange, new Vector2(940, 2)).GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -42);
        p.footer = Text(inner.transform, "Footer", 22, new Vector2(0, -74), new Vector2(940, 36));
        instance = p;
        go.SetActive(false);
    }

    static GameObject Panel(Transform parent, string name, Color c, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = size;
        var img = go.GetComponent<Image>(); img.color = c; img.raycastTarget = false;
        return go;
    }

    static void Edge(Transform parent, Vector2 min, Vector2 max, Vector2 size)
    {
        var rt = Panel(parent, "Edge", Orange, size).GetComponent<RectTransform>();
        rt.anchorMin = min; rt.anchorMax = max; rt.pivot = new Vector2(Mathf.Clamp01(min.x), Mathf.Clamp01(min.y));
        rt.anchoredPosition = Vector2.zero; rt.sizeDelta = size;
    }

    static TextMeshProUGUI Text(Transform parent, string name, float size, Vector2 pos, Vector2 box)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>(); rt.sizeDelta = box; rt.anchoredPosition = pos;
        var t = go.AddComponent<TextMeshProUGUI>();
        t.fontSize = size; t.color = Orange; t.alignment = TextAlignmentOptions.Left; t.richText = false;
        t.enableWordWrapping = false; t.overflowMode = TextOverflowModes.Ellipsis; t.raycastTarget = false;
        return t;
    }
}
