using System.Collections.Generic;
using SpaceDefence.UI;

namespace SpaceDefence.Tests
{
    public sealed class FakeUIService : IUIService
    {
        public readonly HashSet<UIViewTypes> Shown = new HashSet<UIViewTypes>();

        public void ShowView(UIViewTypes type)
        {
            Shown.Add(type);
        }

        public void HideView(UIViewTypes type)
        {
            Shown.Remove(type);
        }
    }
}
