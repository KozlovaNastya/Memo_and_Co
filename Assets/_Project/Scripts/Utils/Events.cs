using System;
using System.Collections.Generic;
using MemoAndCo.Memo;

namespace MemoAndCo.Utils
{
    public static class Events
    {
        // ===================== СЦЕНА / ЖИЗНЕННЫЙ ЦИКЛ =====================

        /// <summary>Игра началась: сцена Gameplay загружена, доска сгенерирована.</summary>
        public static event Action<IReadOnlyList<Player>> OnGameStarted;
        public static void TriggerGameStarted(IReadOnlyList<Player> players)
            => OnGameStarted?.Invoke(players);

        public static event Action<bool> OnPauseToggled;
        public static void TriggerPauseToggled(bool isPaused)
            => OnPauseToggled?.Invoke(isPaused);

        // ===================== КОМАНДЫ ИНФРАСТРУКТУРЕ =====================
        // Эти два события НЕ чистятся в ClearAll(), потому что GameManager
        // (DontDestroyOnLoad) подписан на них на всё время жизни приложения.

        public static event Action OnStartGameRequested;
        public static void TriggerStartGameRequested()
            => OnStartGameRequested?.Invoke();

        public static event Action OnReturnToMainMenuRequested;
        public static void TriggerReturnToMainMenuRequested()
            => OnReturnToMainMenuRequested?.Invoke();

        public static event Action OnRestartRequested;
        public static void TriggerRestartRequested()
            => OnRestartRequested?.Invoke();

        // ===================== КАРТЫ =====================

        public static event Action<Card> OnCardFlipped;
        public static void TriggerCardFlipped(Card card)
            => OnCardFlipped?.Invoke(card);

        public static event Action<Card, Card> OnMatchFound;
        public static void TriggerMatchFound(Card first, Card second)
            => OnMatchFound?.Invoke(first, second);

        public static event Action<Card, Card> OnMatchFailed;
        public static void TriggerMatchFailed(Card first, Card second)
            => OnMatchFailed?.Invoke(first, second);

        public static event Action<bool> OnInputLockChanged;
        public static void TriggerInputLockChanged(bool locked) => OnInputLockChanged?.Invoke(locked);

        public static bool IsInputLocked { get; private set; }
        public static void SetInputLocked(bool locked)
        {
            IsInputLocked = locked;
            OnInputLockChanged?.Invoke(locked);
        }

        // ===================== СЧЁТ И ХОДЫ =====================

        public static event Action<int, int> OnScoreChanged;
        public static void TriggerScoreChanged(int found, int total)
            => OnScoreChanged?.Invoke(found, total);

        public static event Action<Player> OnPlayerScored;
        public static void TriggerPlayerScored(Player player)
            => OnPlayerScored?.Invoke(player);

        public static event Action<Player> OnTurnChanged;
        public static void TriggerTurnChanged(Player currentPlayer)
            => OnTurnChanged?.Invoke(currentPlayer);

        // ===================== КОНЕЦ ИГРЫ =====================

        /// <summary>winner == null означает ничью.</summary>
        public static event Action<Player> OnGameWon;
        public static void TriggerGameWon(Player winner)
            => OnGameWon?.Invoke(winner);

        // ===================== ЗВУК =====================

        public static event Action<string> OnPlaySFX;
        public static void TriggerPlaySFX(string sfxKey)
            => OnPlaySFX?.Invoke(sfxKey);

        // ===================== ОЧИСТКА =====================

        /// <summary>
        /// Чистит сценные события. Вызывается при смене сцены (GameManager).
        /// НЕ трогает OnStartGameRequested / OnReturnToMainMenuRequested / OnRestartRequested,
        /// потому что на них подписан вечный GameManager.
        /// </summary>
        public static void ClearAll()
        {
            OnGameStarted = null;
            OnPauseToggled = null;
            OnCardFlipped = null;
            OnMatchFound = null;
            OnMatchFailed = null;
            OnScoreChanged = null;
            OnPlayerScored = null;
            OnTurnChanged = null;
            OnGameWon = null;
            OnPlaySFX = null;
            // OnStartGameRequested / OnReturnToMainMenuRequested / OnRestartRequested — НЕ чистим!
        }
    }
}