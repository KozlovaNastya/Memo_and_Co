using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MemoAndCo.Memo;
using MemoAndCo.Core;
using System.Collections.Generic;

namespace MemoAndCo.UI
{
    public class GameplayHUD : MonoBehaviour
    {
        [Header("Global HUD")]
        [SerializeField] private TMP_Text totalPairsText;
        [SerializeField] private Image backgroundImage;

        [Header("Players UI Elements")]
        [SerializeField] private TMP_Text[] playerTexts = new TMP_Text[3];

        [Header("Colors")]
        [SerializeField] private Color activePlayerTextColor = Color.black;
        [SerializeField] private Color inactivePlayerTextColor = new Color(0.5f, 0.5f, 0.5f);

        [Header("Win Panel")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private TMP_Text winText;

        [Header("References")]
        [SerializeField] private MemoGameController gameController;

        private void Start()
        {
            if (winPanel != null) winPanel.SetActive(false);

            if (gameController == null)
            {
                Debug.LogError("GameController не привязан в HUD!");
                return;
            }
            gameController.OnScoreChanged += UpdateScoreText;
            gameController.OnGameWon += ShowWinScreen;
            gameController.OnTurnChanged += UpdateTurnHighlight;

            InitializePlayersUI();
        }

        private void OnDestroy()
        {
            if (gameController != null)
            {
                gameController.OnScoreChanged -= UpdateScoreText;
                gameController.OnGameWon -= ShowWinScreen;
                gameController.OnTurnChanged -= UpdateTurnHighlight;
            }
        }

        private void InitializePlayersUI()
        {
            var players = gameController.GetAllPlayers();

            for (int i = 0; i < playerTexts.Length; i++)
            {
                if (playerTexts[i] == null) continue;

                if (i < players.Count)
                {
                    playerTexts[i].gameObject.SetActive(true);
                    playerTexts[i].text = $"{players[i].Name}: 0";
                    playerTexts[i].color = inactivePlayerTextColor;
                }
                else
                {
                    playerTexts[i].gameObject.SetActive(false);
                }
            }
        }

        private void UpdateScoreText(int found, int total)
        {
            if (totalPairsText != null)
                totalPairsText.text = $"Пары: {found} / {total}";
        }

        private void UpdateTurnHighlight(Player activePlayer)
        {
            var players = gameController.GetAllPlayers();

            for (int i = 0; i < players.Count; i++)
            {
                if (i < playerTexts.Length && playerTexts[i] != null)
                {
                    playerTexts[i].text = $"{players[i].Name}: {players[i].Score}";
                    playerTexts[i].color = (i == activePlayer.Index) ? activePlayerTextColor : inactivePlayerTextColor;
                }
            }

            if (backgroundImage != null)
            {
                backgroundImage.color = activePlayer.Color;
            }
        }

        private void ShowWinScreen(Player winner)
        {
            if (winPanel != null)
            {
                winPanel.SetActive(true);

                if (winner != null)
                {
                    winText.text = $"Победил {winner.Name}!\nСчет: {winner.Score} пар!";
                    winText.color = winner.Color;
                }
                else
                {
                    winText.text = "Ничья!";
                    winText.color = Color.black;
                }
            }
        }
    }
}