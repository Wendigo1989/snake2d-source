using UnityEngine;

public class SettingsLayout : MonoBehaviour
{
    [SerializeField] Transform menuRoot;

    void Awake()
    {
        if (menuRoot == null)
            menuRoot = transform.Find("Menu");
        if (menuRoot == null)
            return;

        // Центрируем контейнер Menu
        SetRect(menuRoot, Vector2.zero, new Vector2(900, 600));

        // ЛЕВАЯ КОЛОНКА: 4 кнопки настроек
        SetButton("DifficultyButton", new Vector2(-250, 120), new Vector2(320, 44));
        SetButton("FieldSizeButton",  new Vector2(-250, 65),  new Vector2(320, 44));
        SetButton("SnakeColorButton", new Vector2(-250, 10),  new Vector2(320, 44));
        SetButton("HelpTipsButton",   new Vector2(-250, -45), new Vector2(320, 44));

        // ПРАВАЯ КОЛОНКА: слайдеры громкости
        Transform sliders = menuRoot.Find("Sliders");
        if (sliders != null)
            SetRect(sliders, Vector2.zero, Vector2.zero);

        SetChildRect(sliders, "MenuVolume",    new Vector2(210, 85), new Vector2(240, 24));
        SetChildRect(sliders, "EffectsVolume", new Vector2(210, 15), new Vector2(240, 24));

        // Подписи к слайдерам
        SetChildRect(menuRoot, "MusicText",    new Vector2(210, 125), new Vector2(260, 36));
        SetChildRect(menuRoot, "SettingsText", new Vector2(210, 55),  new Vector2(260, 36));

        // Кнопка BACK — справа внизу
        SetButton("BackButton", new Vector2(210, -90), new Vector2(180, 44));
    }

    void SetButton(string name, Vector2 pos, Vector2 size)
    {
        if (menuRoot == null) return;
        Transform t = menuRoot.Find(name);
        if (t == null) return;

        SetRect(t, pos, size);

        var label = t.GetComponentInChildren<TMPro.TMP_Text>();
        if (label != null)
        {
            label.fontSize = 26;
            label.alignment = TMPro.TextAlignmentOptions.Center;
            label.enableWordWrapping = false;
            label.color = Color.black;
            RectTransform rt = label.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }

    void SetChildRect(Transform parent, string childName, Vector2 pos, Vector2 size)
    {
        if (parent == null) return;
        Transform t = parent.Find(childName);
        if (t == null) return;
        SetRect(t, pos, size);
    }

    void SetRect(Transform t, Vector2 pos, Vector2 size)
    {
        RectTransform rt = t as RectTransform;
        if (rt == null) return;

        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
    }
}