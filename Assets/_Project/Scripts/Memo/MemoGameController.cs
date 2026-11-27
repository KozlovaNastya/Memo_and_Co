using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MemoAndCo.Data;

namespace MemoAndCo.Memo
{
    public class MemoGameController : MonoBehaviour
    {
        [SerializeField] private BoardGenerator boardGenerator;
        [SerializeField] private GameConfig gameConfig;

        public event Action<int, int> OnScoreChanged;
        public event Action<Player> OnGameWon;
        public event Action<Player> OnTurnChanged;
        public event Action<Player> OnPlayerScored;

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

            foreach (var card in allCards)
            {
                card.OnCardClicked += HandleCardClicked;
            }

            OnScoreChanged?.Invoke(pairsFoundTotal, totalPairs);

            OnTurnChanged?.Invoke(turnManager.CurrentPlayer);
        }

        private void SetupPlayersAndTrackers()
        {
            var playersList = new List<Player>();
            Color[] colors = { new Color(0.8f, 0.3f, 0.3f), new Color(0.3f, 0.5f, 0.8f), new Color(0.3f, 0.8f, 0.3f) };

            for (int i = 0; i < gameConfig.playerCount; i++)
            {
                playersList.Add(new Player($"Player {i + 1}", i, colors[i % colors.Length]));
            }

            scoreTracker = new ScoreTracker();
            foreach (var p in playersList)
            {
                scoreTracker.AddPlayer(p);
            }

            turnManager = new TurnManager(playersList);
            turnManager.OnTurnChanged += (player) => OnTurnChanged?.Invoke(player);
            scoreTracker.OnPlayerScored += (player) => OnPlayerScored?.Invoke(player);
        }

        private void HandleCardClicked(Card clickedCard)
        {
            if (isChecking || clickedCard == firstSelectedCard) return;

            clickedCard.FlipUp();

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

                scoreTracker.AddPointToPlayer(turnManager.CurrentPlayer);
                OnScoreChanged?.Invoke(pairsFoundTotal, totalPairs);

                if (pairsFoundTotal >= totalPairs)
                {
                    Player winner = GetWinner();
                    OnGameWon?.Invoke(winner);
                }
                else
                {
                    OnTurnChanged?.Invoke(turnManager.CurrentPlayer);
                }
            }
            else
            {
                firstSelectedCard.FlipDown();
                secondSelectedCard.FlipDown();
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
            {
                if (p.Score == maxScore) winnersCount++;
            }
            return (winnersCount == 1) ? winner : null;
        }
    }
}