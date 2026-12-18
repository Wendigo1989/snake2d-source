using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiplayerManager : MonoBehaviour
{
    [SerializeField] PlayerMovement[] players;
    [SerializeField] MPCanvas canvas;
    [SerializeField] CollectiblesController collectibles;
    [SerializeField] int powerUpCooldownTimer = 3;
    [SerializeField] int gainerFoodScore = 20;
    [SerializeField] int burnerFoodScore = 10;
    [SerializeField] int lengthIncreasePerGainer = 1;
    [SerializeField] int lengthDecreasePerBurner = 1;

    int[] multipliers;
    int[] scores;

    void Start()
    {
        scores = new int[players.Length];
        multipliers = new int[players.Length];
        for (int i = 0; i < players.Length; i++)
        {
            scores[i] = 0;
            multipliers[i] = 1;
        }

        canvas.UpdateScore(scores);

        // Спавним сразу 55 объектов (>50) из конфига
        collectibles.SpawnInitialFoods(collectibles.Config.foodCount, GetPlayerBodyTransforms());

        StartCoroutine(SpawnPowerUp());
    }

    IEnumerator SpawnPowerUp()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(5, 16));
            collectibles.SpawnPowerUp(GetPlayerBodyTransforms());
        }
    }

    List<Transform> GetPlayerBodyTransforms()
    {
        List<Transform> playerBodyTransform = new List<Transform>();
        for (int i = 0; i < players.Length; i++)
            playerBodyTransform.AddRange(players[i].GetBodiesTransform());
        return playerBodyTransform;
    }

    public void FoodConsumed(Player _player, FoodController food)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(SoundType.Food);

        int points = food != null ? food.GetScoreValue() : gainerFoodScore;

        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].player == _player)
            {
                for (int j = 0; j < lengthIncreasePerGainer; j++)
                    players[i].AddBody();
                scores[i] += points * multipliers[i];
                break;
            }
        }

        canvas.UpdateScore(scores);

        // Восполняем съеденную еду, чтобы на поле всегда было >50 объектов
        collectibles.SpawnFood(GetPlayerBodyTransforms());
    }

    public void PowerUpConsumed(Player _player, PowerUpType _powerUpType)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(SoundType.PowerUp);

        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].player == _player)
            {
                if (_powerUpType == PowerUpType.Multiplier)
                {
                    StartCoroutine(DoubleScore(i));
                    break;
                }
                players[i].PowerUp(_powerUpType, powerUpCooldownTimer);
            }
        }
        canvas.PowerUpModifier(_player, _powerUpType, powerUpCooldownTimer);
    }

    IEnumerator DoubleScore(int index)
    {
        multipliers[index] = 2;
        yield return new WaitForSeconds(powerUpCooldownTimer);
        multipliers[index] = 1;
    }

    public void PauseGameTrigger()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(SoundType.Button);
        Time.timeScale = Time.timeScale == 0 ? 1 : 0;
        canvas.PauseScreenUI();
    }

    public void GameOver(Player player)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(SoundType.GameOver);
        Time.timeScale = 0;
        canvas.GameOverUI(scores, player);
    }

    public void MainMenu()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(SoundType.Button);
        if (Time.timeScale == 0) Time.timeScale = 1;
        LevelManager.Instance.LoadMainMenu();
    }

    public void RestartLevel()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(SoundType.Button);
        if (Time.timeScale == 0) Time.timeScale = 1;
        LevelManager.Instance.ReloadCurrentLevel();
    }

    public void ExitGame()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(SoundType.Button);
        LevelManager.Instance.QuitGame();
    }
}