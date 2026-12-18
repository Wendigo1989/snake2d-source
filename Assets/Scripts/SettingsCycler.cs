using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum SettingType
{
    Difficulty,
    FieldSize,
    SnakeColor,
    HelpTips
}

public class SettingsCycler : MonoBehaviour
{
    [SerializeField] SettingType settingType;
    TMP_Text label;
    Button button;

    void Awake()
    {
        label = GetComponentInChildren<TMP_Text>();
        button = GetComponent<Button>();

        StyleButton();
    }

    void Start()
    {
        if (button != null)
            button.onClick.AddListener(OnClick);
        UpdateLabel();
    }

    void StyleButton()
    {
        if (label != null)
        {
            label.fontSize = 26;
            label.alignment = TextAlignmentOptions.Center;
            label.enableWordWrapping = false;
            label.color = Color.black;
            RectTransform rt = label.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        if (button != null && button.targetGraphic != null)
        {
            button.targetGraphic.color = new Color(0.2f, 1f, 0.2f, 1f); // ярко-зелёный Fill, как у BACK
        }
    }

    void OnClick()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(SoundType.Button);

        switch (settingType)
        {
            case SettingType.Difficulty:
                int diff = (PlayerPrefs.GetInt("Difficulty", 1) + 1) % 3;
                PlayerPrefs.SetInt("Difficulty", diff);
                break;

            case SettingType.FieldSize:
                int size = (PlayerPrefs.GetInt("FieldSize", 1) + 1) % 2;
                PlayerPrefs.SetInt("FieldSize", size);
                break;

            case SettingType.SnakeColor:
                int color = (PlayerPrefs.GetInt("SnakeColor", 0) + 1) % 4;
                PlayerPrefs.SetInt("SnakeColor", color);
                break;

            case SettingType.HelpTips:
                int tips = (PlayerPrefs.GetInt("ShowHelpTips", 1) + 1) % 2;
                PlayerPrefs.SetInt("ShowHelpTips", tips);
                break;
        }

        PlayerPrefs.Save();
        UpdateLabel();
    }

    void UpdateLabel()
    {
        if (label == null) return;

        switch (settingType)
        {
            case SettingType.Difficulty:
                int diff = PlayerPrefs.GetInt("Difficulty", 1);
                label.text = "DIFF: " + (diff == 0 ? "EASY" : diff == 1 ? "NORMAL" : "HARD");
                break;

            case SettingType.FieldSize:
                int size = PlayerPrefs.GetInt("FieldSize", 1);
                label.text = "FIELD: " + (size == 0 ? "SMALL" : "BIG");
                break;

            case SettingType.SnakeColor:
                int color = PlayerPrefs.GetInt("SnakeColor", 0);
                string[] colors = { "GREEN", "CYAN", "YELLOW", "RED" };
                label.text = "COLOR: " + colors[Mathf.Clamp(color, 0, colors.Length - 1)];
                break;

            case SettingType.HelpTips:
                int tips = PlayerPrefs.GetInt("ShowHelpTips", 1);
                label.text = "HINTS: " + (tips == 1 ? "ON" : "OFF");
                break;
        }
    }
}