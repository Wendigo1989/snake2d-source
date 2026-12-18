using UnityEngine;
using TMPro;
using System.Collections;

public class MPCanvas : MonoBehaviour
{
    [SerializeField] TMP_Text[] scores;
    [SerializeField] TMP_Text[] gameOverScore;
    [SerializeField] GameObject gameOverUI;
    [SerializeField] GameObject pauseScreenUI;
    [SerializeField] TMP_Text winnerText;
    [SerializeField] GameObject[] helpTips;
    [SerializeField] GameObject[] PowerUpUI;

    CanvasGroup[] P1_powers;
    CanvasGroup[] P2_powers;

    void Start()
    {
        if (PlayerPrefs.GetInt("ShowHelpTips", 1) == 1)
        {
            StartCoroutine(HelpFlash());
        }
        else
        {
            foreach (var item in helpTips)
            {
                if (item != null)
                    item.SetActive(false);
            }
        }

        if (PowerUpUI != null && PowerUpUI.Length >= 2)
        {
            if (PowerUpUI[0] != null)
                P1_powers = PowerUpUI[0].GetComponentsInChildren<CanvasGroup>();
            if (PowerUpUI[1] != null)
                P2_powers = PowerUpUI[1].GetComponentsInChildren<CanvasGroup>();
        }
    }

    public void UpdateScore(int[] _scores)
    {
        for (int i = 0; i < _scores.Length && i < scores.Length; i++)
        {
            if (scores[i] != null)
                scores[i].text = _scores[i].ToString();
        }
    }

    public void GameOverUI(int[] _scores, Player player)
    {
        int maxScore = 0;
        int playerid = 0;
        for (int i = 0; i < _scores.Length; i++)
        {
            if (i < gameOverScore.Length && gameOverScore[i] != null)
                gameOverScore[i].text = _scores[i].ToString();

            if (_scores[i] > maxScore)
            {
                maxScore = _scores[i];
                playerid = i + 1;
            }
        }

        if (_scores.Length > 1 && winnerText != null)
        {
            if (player == Player.Player1)
                winnerText.text = "Player " + 2 + " is the winner!";
            else
                winnerText.text = "Player " + 1 + " is the winner!";
            winnerText.gameObject.SetActive(true);
        }

        if (gameOverUI != null)
            gameOverUI.SetActive(true);
    }

    public void PauseScreenUI()
    {
        if (pauseScreenUI != null)
            pauseScreenUI.SetActive(!pauseScreenUI.activeInHierarchy);
    }

    IEnumerator HelpFlash()
    {
        foreach (var item in helpTips)
        {
            if (item != null)
                item.SetActive(true);
        }

        yield return new WaitForSeconds(5f);

        foreach (var item in helpTips)
        {
            if (item != null)
                item.SetActive(false);
        }
    }

    IEnumerator PowerUpEnabled(CanvasGroup canvas, int timer)
    {
        if (canvas == null) yield break;
        Debug.Log("Timer start");
        canvas.alpha = 1f;
        yield return new WaitForSeconds(timer);
        Debug.Log("Timer over");
        canvas.alpha = 0.3f;
    }

    public void PowerUpModifier(Player _player, PowerUpType _powerUpType, int timer)
    {
        if (_player == Player.Player1)
        {
            if (P1_powers == null) return;
            switch (_powerUpType)
            {
                case PowerUpType.Shield:
                    if (P1_powers.Length > 0) StartCoroutine(PowerUpEnabled(P1_powers[0], timer));
                    break;
                case PowerUpType.Multiplier:
                    if (P1_powers.Length > 1) StartCoroutine(PowerUpEnabled(P1_powers[1], timer));
                    break;
                case PowerUpType.SpeedBoost:
                    if (P1_powers.Length > 2) StartCoroutine(PowerUpEnabled(P1_powers[2], timer));
                    break;
            }
        }
        else
        {
            if (P2_powers == null) return;
            switch (_powerUpType)
            {
                case PowerUpType.Shield:
                    if (P2_powers.Length > 0) StartCoroutine(PowerUpEnabled(P2_powers[0], timer));
                    break;
                case PowerUpType.Multiplier:
                    if (P2_powers.Length > 1) StartCoroutine(PowerUpEnabled(P2_powers[1], timer));
                    break;
                case PowerUpType.SpeedBoost:
                    if (P2_powers.Length > 2) StartCoroutine(PowerUpEnabled(P2_powers[2], timer));
                    break;
            }
        }
    }
}