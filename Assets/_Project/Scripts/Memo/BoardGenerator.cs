using MemoAndCo.UI;
using MemoAndCo.Utils;
using System.Collections.Generic;
using UnityEngine;

namespace MemoAndCo.Memo
{
    public class BoardGenerator : MonoBehaviour
    {
        [SerializeField] private Card cardPrefab;
        [SerializeField] private Transform boardParent;
        [SerializeField] private BoardUI boardUI;

        public List<Card> GenerateBoard(int rows, int columns)
        {
            if (boardUI != null)
                boardUI.SetupGrid(columns);
            int pairCount = rows * columns / 2;
            int[] pairIds = new int[pairCount * 2];
            for (int i = 0; i < pairIds.Length; i++)
            {
                pairIds[i] = (i / 2) + 1;
            }
            FisherYaets.Shuffle(pairIds);
            List<Card> cards = new List<Card>();
            for (int i = 0; i < pairIds.Length; i++)
            {
                Card newCard = Instantiate(cardPrefab, boardParent);
                newCard.Setup(pairIds[i]);
                cards.Add(newCard);
            }
            return cards;
        }
    }
}