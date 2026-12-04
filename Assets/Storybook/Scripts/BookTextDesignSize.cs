using UnityEngine;

namespace CartoonInsectJigsaw
{
    internal sealed class BookTextDesignSize : MonoBehaviour
    {
        internal float Minimum { get; set; }
        internal float Maximum { get; set; }

        private void OnDestroy()
        {
            BookUI.UnregisterText(GetComponent<TMPro.TextMeshProUGUI>());
        }
    }
}
