using MemoAndCo.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MemoAndCo.Memo
{
    public class MemoGameController : MonoBehaviour
    {
        [SerializeField] private BoardGenerator boardGenerator;
        [SerializeField] private GameConfig gameConfig;

        public event Action<int, int> OnScoreChanged;
        public event Action OnGameWon;

        private List<Card> allCards;
        private Card firstSelectedCard;
        private Card secondSelectedCard;
        private bool isChecking;

        private int pairsFound = 0;
        private int totalPairs = 0;

        private void Start()
        {
            StartGame();
        }

        public void StartGame()
        {
            int rows = gameConfig.rows;
            int columns = gameConfig.columns;
            allCards = boardGenerator.GenerateBoard(rows, columns);
            totalPairs = allCards.Count / 2;
            pairsFound = 0;

            foreach (var card in allCards)
            {
                card.OnCardClicked += HandleCardClicked;
            }

            OnScoreChanged?.Invoke(pairsFound, totalPairs);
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
                pairsFound++;

                OnScoreChanged?.Invoke(pairsFound, totalPairs);

                if (pairsFound >= totalPairs)
                {
                    OnGameWon?.Invoke();
                }
            }
            else
            {
                firstSelectedCard.FlipDown();
                secondSelectedCard.FlipDown();
            }

            firstSelectedCard = null;
            secondSelectedCard = null;
            isChecking = false;
        }
    }
}