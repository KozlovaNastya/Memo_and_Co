using UnityEngine;
using UnityEngine.UI;

namespace MemoAndCo.UI
{
    public class BoardUI : MonoBehaviour
    {
        private GridLayoutGroup gridLayout;

        private void Awake()
        {
            gridLayout = GetComponent<GridLayoutGroup>();
        }

        public void SetupGrid(int columns)
        {
            if (gridLayout == null) return;
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = columns;
        }
    }
}