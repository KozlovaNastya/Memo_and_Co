using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MemoAndCo.Memo;
using MemoAndCo.Core;

namespace MemoAndCo.UI
{
    public class GameplayHUD : MonoBehaviour
    {
        [Header("HUD Elements")]
        [SerializeField] private TMP_Text scoreText;

        [Header("Win Panel")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private TMP_Text winText;
        [SerializeField] private Button returnButton;

        [Header("References")]
        [SerializeField] private MemoGameController gameController;

        private void Start()
        {
            if (winPanel != null) winPanel.SetActive(false);

            if (gameController == null)
            {
                Debug.LogError("GameController не привязан в инспекторе!");
                return;
            }

            gameController.OnScoreChanged += UpdateScore;
            gameController.OnGameWon += ShowWinScreen;

            if (returnButton != null)
            {
                returnButton.onClick.AddListener(OnReturnToMenuClicked);
            }
        }

        private void OnDestroy()
        {
            if (gameController != null)
            {
                gameController.OnScoreChanged -= UpdateScore;
                gameController.OnGameWon -= ShowWinScreen;
            }

            if (returnButton != null)
            {
                returnButton.onClick.RemoveListener(OnReturnToMenuClicked);
            }
        }

        private void UpdateScore(int found, int total)
        {
            if (scoreText != null)
                scoreText.text = $"Пары: {found} / {total}";
        }

        private void ShowWinScreen()
        {
            if (winPanel != null)
            {
                winPanel.SetActive(true);
                winText.text = "Победа!";
            }
        }

        private void OnReturnToMenuClicked()
        {
            if (SceneLoader.Instance != null)
                SceneLoader.Instance.LoadMainMenu();
        }
    }
}