using MemoAndCo.Memo;
using MemoAndCo.Utils;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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
        [SerializeField] private Button restartButton;
        [SerializeField] private Button toMainMenuButton;

        private IReadOnlyList<Player> _players;

        private void Awake()
        {
            if (winPanel != null) winPanel.SetActive(false);
        }

        private void OnEnable()
        {
            Events.OnGameStarted += HandleGameStarted;
            Events.OnScoreChanged += UpdateScoreText;
            Events.OnPlayerScored += UpdatePlayerScore;
            Events.OnTurnChanged += UpdateTurnHighlight;
            Events.OnGameWon += ShowWinScreen;
            restartButton.onClick.AddListener(OnRestartClicked);
            toMainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void OnDisable()
        {
            Events.OnGameStarted -= HandleGameStarted;
            Events.OnScoreChanged -= UpdateScoreText;
            Events.OnPlayerScored -= UpdatePlayerScore;
            Events.OnTurnChanged -= UpdateTurnHighlight;
            Events.OnGameWon -= ShowWinScreen;
            restartButton.onClick.RemoveListener(OnRestartClicked);
            toMainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
        }

        private void HandleGameStarted(IReadOnlyList<Player> players)
        {
            _players = players;
            InitializePlayersUI();
        }

        private void InitializePlayersUI()
        {
            if (_players == null) return;

            for (int i = 0; i < playerTexts.Length; i++)
            {
                if (playerTexts[i] == null) continue;

                if (i < _players.Count)
                {
                    playerTexts[i].gameObject.SetActive(true);
                    playerTexts[i].text = $"{_players[i].Name}: 0";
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

        private void UpdatePlayerScore(Player player)
        {
            if (player == null) return;
            if (player.Index < playerTexts.Length && playerTexts[player.Index] != null)
                playerTexts[player.Index].text = $"{player.Name}: {player.Score}";
        }

        private void UpdateTurnHighlight(Player activePlayer)
        {
            if (_players == null) return;

            for (int i = 0; i < _players.Count; i++)
            {
                if (i < playerTexts.Length && playerTexts[i] != null)
                {
                    playerTexts[i].text = $"{_players[i].Name}: {_players[i].Score}";
                    playerTexts[i].color = (i == activePlayer.Index)
                        ? activePlayerTextColor
                        : inactivePlayerTextColor;
                }
            }

            if (backgroundImage != null)
                backgroundImage.color = activePlayer.Color;
        }

        private void ShowWinScreen(Player winner)
        {
            if (winPanel == null) return;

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
        private void OnRestartClicked()
        {
            Events.TriggerRestartRequested();
        }
        private void OnMainMenuClicked()
        {
            Events.TriggerReturnToMainMenuRequested();
        }
    }
}