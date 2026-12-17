using SpaceDefence.Events;
using UnityEngine;
using Zenject;

namespace SpaceDefence.UI
{
    public sealed class LoadingView : UIView
    {
        [SerializeField] private GameObject _loadingLabel;
        [SerializeField] private GameObject _errorLabel;

        private IEventsService _events;

        public override UIViewTypes Type => UIViewTypes.Loading;

        [Inject]
        private void Construct(IEventsService events)
        {
            _events = events;
            _events.AddListener<OnGameConfigsLoadedGameEvent>(OnConfigsLoaded);
        }

        private void OnDestroy()
        {
            _events?.RemoveListener<OnGameConfigsLoadedGameEvent>(OnConfigsLoaded);
        }

        private void OnConfigsLoaded(OnGameConfigsLoadedGameEvent message)
        {
            _loadingLabel.SetActive(message.IsSuccess);
            _errorLabel.SetActive(!message.IsSuccess);
        }
    }
}
