using MemoAndCo.Data;
using MemoAndCo.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MemoAndCo.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Панели")]
        [SerializeField] private GameObject startGamePanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Button startGameButton1;
        [SerializeField] private Button startGameButton2;

        [Header("Настройки Сложности")]
        [SerializeField] private Toggle toggle4x4;
        [SerializeField] private Toggle toggle6x4;
        [SerializeField] private Toggle toggle6x6;

        [Header("Настройки Игроков")]
        [SerializeField] private Toggle togglePlayer1;
        [SerializeField] private Toggle togglePlayer2;
        [SerializeField] private Toggle togglePlayer3;

        [Header("Конфиг")]
        [SerializeField] private GameConfig gameConfig;

        private void Awake()
        {
            gameConfig.ResetToDefaults();
        }

        private void Start()
        {
            if (startGamePanel != null) startGamePanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);

            if (startGameButton1 != null) startGameButton1.onClick.AddListener(ShowStartPanel);
            if (startGameButton2 != null) startGameButton2.onClick.AddListener(OnStartClicked);

            if(toggle4x4 != null) toggle4x4.onValueChanged.AddListener(isOn => { if (isOn) SetBoardSize(4, 4); });
            if (toggle6x4 != null) toggle6x4.onValueChanged.AddListener(isOn => { if (isOn) SetBoardSize(4, 6); });
            if (toggle6x6 != null) toggle6x6.onValueChanged.AddListener(isOn => { if (isOn) SetBoardSize(6, 6); });

            if (togglePlayer1 != null) togglePlayer1.onValueChanged.AddListener(isOn => { if (isOn) SetPlayerCount(1); });
            if (togglePlayer2 != null) togglePlayer2.onValueChanged.AddListener(isOn => { if (isOn) SetPlayerCount(2); });
            if (togglePlayer3 != null) togglePlayer3.onValueChanged.AddListener(isOn => { if (isOn) SetPlayerCount(3); });
        }

        private void OnDestroy()
        {
            if (startGameButton1 != null) startGameButton1.onClick.RemoveListener(ShowStartPanel);
            if (startGameButton2 != null) startGameButton2.onClick.RemoveListener(OnStartClicked);
        }

        private void SetBoardSize(int rows, int columns)
        {
            gameConfig.rows = rows;
            gameConfig.columns = columns;
        }

        private void SetPlayerCount(int count)
        {
            gameConfig.playerCount = count;
        }

        private void OnStartClicked()
        {
            Events.TriggerStartGameRequested();
        }

        public void ShowStartPanel()
        {
            if (startGamePanel != null)
                startGamePanel.SetActive(!startGamePanel.activeSelf);
        }

        public void ShowSettingsPanel()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(!settingsPanel.activeSelf);
        }
    }
}