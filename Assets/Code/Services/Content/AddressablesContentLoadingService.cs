using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace SpaceDefence.Content
{
    public sealed class AddressablesContentLoadingService : IContentLoadingService
    {
        public void LoadAsync<T>(string key, Action<T> onSuccess, Action onFailed) where T : UnityEngine.Object
        {
            Addressables.LoadAssetAsync<T>(key).Completed += handle =>
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    onSuccess.Invoke(handle.Result);
                    return;
                }

                Debug.LogError($"AddressablesContentLoadingService: cannot load '{key}'. Check its address in the Configs group.");
                Addressables.Release(handle);
                onFailed.Invoke();
            };
        }
    }
}
