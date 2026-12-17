using System;

namespace SpaceDefence.Content
{
    public interface IContentLoadingService
    {
        void LoadAsync<T>(string key, Action<T> onSuccess, Action onFailed) where T : UnityEngine.Object;
    }
}
