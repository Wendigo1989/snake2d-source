using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[DefaultExecutionOrder(-100)]
public class CollectiblesController : MonoBehaviour
{
    [SerializeField] GameObject foodPrefab;
    [SerializeField] GameObject powerUpPrefab;
    [SerializeField] Transform LeftBorder;
    [SerializeField] Transform RightBorder;
    [SerializeField] Transform TopBorder;
    [SerializeField] Transform BottomBorder;
    [SerializeField] Transform FoodSection;
    [SerializeField] Transform PowerUpSection;

    public LevelConfigData Config { get; private set; }

    float minX, minY, maxX, maxY;
    float newX, newY;
    float newX2, newY2;
    bool foodFlag, powerFlag;

    void Awake()
    {
        Config = LevelConfig.Load();

        // Применяем настройку размера поля (0 = Маленькое, 1 = Большое)
        int fieldSize = PlayerPrefs.GetInt("FieldSize", 1);
        if (fieldSize == 0)
        {
            Config.fieldWidth *= 0.85f;
            Config.fieldHeight *= 0.85f;
            Config.foodCount = Mathf.Max(55, Config.foodCount);
        }
        else
        {
            Config.fieldWidth *= 1.15f;
            Config.fieldHeight *= 1.15f;
            Config.foodCount = Mathf.Max(70, Config.foodCount);
        }

        // Применяем настройку сложности (0 = Лёгкая, 1 = Средняя, 2 = Сложная)
        int difficulty = PlayerPrefs.GetInt("Difficulty", 1);
        if (difficulty == 0)
        {
            Config.initialSpeed *= 1.4f; // Медленнее
        }
        else if (difficulty == 2)
        {
            Config.initialSpeed *= 0.65f; // Быстрее
        }

        ApplyConfigToField();

        minX = LeftBorder.position.x + 0.5f;
        maxX = RightBorder.position.x - 0.5f;
        minY = BottomBorder.position.y + 0.5f;
        maxY = TopBorder.position.y - 0.5f;

        PlayerMovement[] players = FindObjectsOfType<PlayerMovement>();
        foreach (var pm in players)
        {
            pm.ApplyConfig(minX, maxX, minY, maxY, Config.initialSpeed, 0.5f);
        }

        Debug.Log($"Поле из конфига и настроек: {Config.fieldWidth:F1}x{Config.fieldHeight:F1}, еды: {Config.foodCount}, шаг: {Config.initialSpeed:F2}");
    }

    void ApplyConfigToField()
    {
        if (LeftBorder == null || RightBorder == null || TopBorder == null || BottomBorder == null)
            return;

        float origWidth = RightBorder.position.x - LeftBorder.position.x;
        float origHeight = TopBorder.position.y - BottomBorder.position.y;
        if (origWidth <= 0.01f || origHeight <= 0.01f)
            return;

        float centerX = (LeftBorder.position.x + RightBorder.position.x) * 0.5f;
        float centerY = (BottomBorder.position.y + TopBorder.position.y) * 0.5f;

        float newWidth = Config.fieldWidth;
        float newHeight = Config.fieldHeight;

        ScaleWallLength(LeftBorder, newHeight / origHeight, true);
        ScaleWallLength(RightBorder, newHeight / origHeight, true);
        ScaleWallLength(BottomBorder, newWidth / origWidth, false);
        ScaleWallLength(TopBorder, newWidth / origWidth, false);

        LeftBorder.position = new Vector3(centerX - newWidth * 0.5f, centerY, LeftBorder.position.z);
        RightBorder.position = new Vector3(centerX + newWidth * 0.5f, centerY, RightBorder.position.z);
        BottomBorder.position = new Vector3(centerX, centerY - newHeight * 0.5f, BottomBorder.position.z);
        TopBorder.position = new Vector3(centerX, centerY + newHeight * 0.5f, TopBorder.position.z);

        if (Camera.main != null)
        {
            float factor = Mathf.Max(newWidth / origWidth, newHeight / origHeight);
            Camera.main.orthographicSize *= factor;
        }
    }

    void ScaleWallLength(Transform wall, float factor, bool vertical)
    {
        if (wall == null) return;
        Vector3 scale = wall.localScale;

        if (vertical)
        {
            if (Mathf.Abs(wall.up.y) >= Mathf.Abs(wall.right.y))
                scale.y *= factor;
            else
                scale.x *= factor;
        }
        else
        {
            if (Mathf.Abs(wall.right.x) >= Mathf.Abs(wall.up.x))
                scale.x *= factor;
            else
                scale.y *= factor;
        }

        wall.localScale = scale;
    }

    public void SpawnInitialFoods(int count, List<Transform> playerbodies)
    {
        HashSet<Vector2> occupied = new HashSet<Vector2>();
        foreach (var b in playerbodies)
        {
            if (b != null)
                occupied.Add(new Vector2(Mathf.Round(b.position.x * 2) / 2, Mathf.Round(b.position.y * 2) / 2));
        }

        int spawned = 0;
        int safety = 0;
        int maxAttempts = count * 150;

        while (spawned < count && safety < maxAttempts)
        {
            safety++;
            float x = Mathf.Round(Random.Range(minX, maxX) * 2) / 2;
            float y = Mathf.Round(Random.Range(minY, maxY) * 2) / 2;
            Vector2 pos = new Vector2(x, y);

            if (occupied.Contains(pos)) continue;

            occupied.Add(pos);
            GameObject newFood = Instantiate(foodPrefab, new Vector3(x, y, 0f), Quaternion.identity);
            newFood.transform.parent = FoodSection;
            spawned++;
        }

        Debug.Log($"Заспавнено еды: {spawned} (попыток: {safety})");
    }

    public void SpawnFood(List<Transform> playerbodies)
    {
        foodFlag = false;
        int attempts = 0;

        do
        {
            foodFlag = false;
            attempts++;
            newX = Mathf.Round(Random.Range(minX, maxX) * 2) / 2;
            newY = Mathf.Round(Random.Range(minY, maxY) * 2) / 2;

            foreach (var item in playerbodies)
            {
                if (item == null) continue;

                if (Mathf.Abs(item.position.x - newX) < 0.1f && Mathf.Abs(item.position.y - newY) < 0.1f)
                {
                    foodFlag = true;
                    break;
                }
            }
        } while (foodFlag && attempts < 100);

        Vector3 newPos = new Vector3(newX, newY, 0f);
        GameObject newFood = Instantiate(foodPrefab, newPos, Quaternion.identity);
        newFood.transform.parent = FoodSection;
    }

    public void SpawnPowerUp(List<Transform> playerbodies)
    {
        playerbodies.AddRange(GetFoodTransforms());
        powerFlag = false;
        int attempts = 0;

        do
        {
            powerFlag = false;
            attempts++;
            newX2 = Mathf.Round(Random.Range(minX, maxX) * 2) / 2;
            newY2 = Mathf.Round(Random.Range(minY, maxY) * 2) / 2;

            foreach (var item in playerbodies)
            {
                if (item == null) continue;

                if (Mathf.Abs(item.position.x - newX2) < 0.1f && Mathf.Abs(item.position.y - newY2) < 0.1f)
                {
                    powerFlag = true;
                    break;
                }
            }
        } while (powerFlag && attempts < 100);

        Vector3 newPos = new Vector3(newX2, newY2, 0f);
        GameObject newPower = Instantiate(powerUpPrefab, newPos, Quaternion.identity);
        newPower.transform.parent = PowerUpSection;
    }

    List<Transform> GetFoodTransforms()
    {
        List<Transform> foodTransforms = new List<Transform>();
        foodTransforms.AddRange(transform.GetComponentsInChildren<Transform>());
        return foodTransforms;
    }
}