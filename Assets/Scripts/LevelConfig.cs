using System;
using UnityEngine;

[Serializable]
public class LevelConfigData
{
    public float fieldWidth = 10f;
    public float fieldHeight = 14f;
    public float initialSpeed = 0.5f;
    public int foodCount = 55;
}

public static class LevelConfig
{
    private const string ConfigPath = "levelConfig";

    public static LevelConfigData Load()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(ConfigPath);
        if (jsonFile == null)
        {
            Debug.LogWarning("Файл Resources/levelConfig.json не найден! Используются значения по умолчанию.");
            return new LevelConfigData();
        }

        LevelConfigData data = JsonUtility.FromJson<LevelConfigData>(jsonFile.text);
        if (data == null)
        {
            Debug.LogWarning("Ошибка чтения levelConfig.json! Используются значения по умолчанию.");
            return new LevelConfigData();
        }

        return data;
    }
}