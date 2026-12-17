using System;
using UnityEngine;

namespace SpaceDefence.UI
{
    public sealed class UIService : MonoBehaviour, IUIService
    {
        [SerializeField] private UIView[] _views = Array.Empty<UIView>();

        public void ShowView(UIViewTypes type)
        {
            GetView(type).Show();
        }

        public void HideView(UIViewTypes type)
        {
            GetView(type).Hide();
        }

        private UIView GetView(UIViewTypes type)
        {
            foreach (UIView view in _views)
            {
                if (view.Type == type)
                    return view;
            }

            throw new ArgumentException($"UIService has no view of type {type}.", nameof(type));
        }
    }
}
