using UnityEngine;

namespace SpaceDefence.UI
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private Rect _appliedArea;
        private Vector2Int _appliedScreenSize;

        private void OnEnable()
        {
            Apply();
        }

        private void Update()
        {
            if (_appliedArea != Screen.safeArea || _appliedScreenSize.x != Screen.width || _appliedScreenSize.y != Screen.height)
                Apply();
        }

        private void Apply()
        {
            if (Screen.width <= 0 || Screen.height <= 0)
                return;

            _appliedArea = Screen.safeArea;
            _appliedScreenSize = new Vector2Int(Screen.width, Screen.height);
            RectTransform rectTransform = (RectTransform)transform;
            rectTransform.anchorMin = new Vector2(_appliedArea.xMin / Screen.width, _appliedArea.yMin / Screen.height);
            rectTransform.anchorMax = new Vector2(_appliedArea.xMax / Screen.width, _appliedArea.yMax / Screen.height);
        }
    }
}
