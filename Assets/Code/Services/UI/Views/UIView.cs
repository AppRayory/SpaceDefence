using UnityEngine;

namespace SpaceDefence.UI
{
    public abstract class UIView : MonoBehaviour
    {
        public abstract UIViewTypes Type { get; }

        public virtual void Show()
        {
            gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
