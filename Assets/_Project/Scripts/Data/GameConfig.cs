using UnityEngine;

namespace MemoAndCo.Data
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "MemoAndCo/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Board Settings")]
        public int rows = 4;
        public int columns = 4;

        [Header("Players")]
        [Range(1, 3)]
        public int playerCount = 1;
        public void ResetToDefaults()
        {
            rows = 4;
            columns = 4;
            playerCount = 1;
        }
    }
}