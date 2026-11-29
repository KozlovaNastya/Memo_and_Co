using MemoAndCo.Data;
using MemoAndCo.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MemoAndCo.Memo
{
    public class MemoGameController : MonoBehaviour
    {
        [SerializeField] private BoardGenerator boardGenerator;
        [SerializeField] private GameConfig gameConfig;

        private ScoreTracker scoreTracker;
        private TurnManager turnManager;
        private List<Card> allCards;

        private Card firstSelectedCard;
        private Card secondSelectedCard;
        private bool isChecking;
        private int pairsFoundTotal = 0;
        private int totalPairs = 0;

        private void Start()
        {
            SetupPlayersAndTrackers();

            allCards = boardGenerator.GenerateBoard(gameConfig.rows, gameConfig.columns);
            if (allCards == null) return;

            totalPairs = allCards.Count / 2;
            pairsFoundTotal = 0;

            // явный сигнал старта Ч HUD/FX/EndGame подпишутс€ и получат список игроков
            Events.TriggerGameStarted(scoreTracker.Players);
            Events.TriggerScoreChanged(pairsFoundTotal, totalPairs);
            Events.TriggerTurnChanged(turnManager.CurrentPlayer);
        }

        private void OnEnable()
        {
            Events.OnCardFlipped += HandleCardFlipped;
        }

        private void OnDisable()
        {
            Events.OnCardFlipped -= HandleCardFlipped;
        }

        private void SetupPlayersAndTrackers()
        {
            var playersList = new List<Player>();
            Color[] colors = {
                new Color(0.8f, 0.3f, 0.3f),
                new Color(0.3f, 0.5f, 0.8f),
                new Color(0.3f, 0.8f, 0.3f)
            };

            for (int i = 0; i < gameConfig.playerCount; i++)
                playersList.Add(new Player($"Player {i + 1}", i, colors[i % colors.Length]));

            scoreTracker = new ScoreTracker();
            foreach (var p in playersList)
                scoreTracker.AddPlayer(p);

            turnManager = new TurnManager(playersList);

            // ѕробрасываем локальные событи€ трекеров в общую шину
            turnManager.OnTurnChanged += Events.TriggerTurnChanged;
            scoreTracker.OnPlayerScored += Events.TriggerPlayerScored;
        }

        private void HandleCardFlipped(Card clickedCard)
        {
            if (isChecking || clickedCard == firstSelectedCard) return;

            if (firstSelectedCard == null)
            {
                firstSelectedCard = clickedCard;
            }
            else
            {
                secondSelectedCard = clickedCard;
                StartCoroutine(CheckMatchRoutine());
            }
        }

        private IEnumerator CheckMatchRoutine()
        {
            isChecking = true;
            yield return new WaitForSeconds(0.5f);

            if (firstSelectedCard.PairId == secondSelectedCard.PairId)
            {
                firstSelectedCard.Lock();
                secondSelectedCard.Lock();
                pairsFoundTotal++;

                Events.TriggerMatchFound(firstSelectedCard, secondSelectedCard);
                scoreTracker.AddPointToPlayer(turnManager.CurrentPlayer);
                Events.TriggerScoreChanged(pairsFoundTotal, totalPairs);

                if (pairsFoundTotal >= totalPairs)
                {
                    Player winner = GetWinner();
                    Events.TriggerGameWon(winner);
                }
            }
            else
            {
                firstSelectedCard.FlipDown();
                secondSelectedCard.FlipDown();
                Events.TriggerMatchFailed(firstSelectedCard, secondSelectedCard);
                turnManager.NextTurn();
            }

            firstSelectedCard = null;
            secondSelectedCard = null;
            isChecking = false;
        }

        public IReadOnlyList<Player> GetAllPlayers()
        {
            if (scoreTracker == null) return new List<Player>();
            return scoreTracker.Players;
        }

        private Player GetWinner()
        {
            var players = scoreTracker.Players;
            int maxScore = 0;
            Player winner = null;

            foreach (var p in players)
            {
                if (p.Score > maxScore)
                {
                    maxScore = p.Score;
                    winner = p;
                }
            }

            int winnersCount = 0;
            foreach (var p in players)
                if (p.Score == maxScore) winnersCount++;

            return (winnersCount == 1) ? winner : null;
        }
    }
}