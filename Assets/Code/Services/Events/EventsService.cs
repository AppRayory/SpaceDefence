using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.Events
{
    public sealed class EventsService : IEventsService
    {
        private readonly Dictionary<Type, Delegate> _listeners = new Dictionary<Type, Delegate>();

        public void AddListener<T>(Action<T> listener) where T : struct, IGameEventsData
        {
            _listeners.TryGetValue(typeof(T), out Delegate current);
            if (current != null && Array.IndexOf(current.GetInvocationList(), listener) >= 0)
            {
                Debug.LogError($"EventsService: duplicate listener for {typeof(T).Name}.");
                return;
            }

            _listeners[typeof(T)] = Delegate.Combine(current, listener);
        }

        public void RemoveListener<T>(Action<T> listener) where T : struct, IGameEventsData
        {
            if (_listeners.TryGetValue(typeof(T), out Delegate current))
                _listeners[typeof(T)] = Delegate.Remove(current, listener);
        }

        public void SendMessage<T>(T message) where T : struct, IGameEventsData
        {
            if (_listeners.TryGetValue(typeof(T), out Delegate current) && current is Action<T> action)
                action.Invoke(message);
        }
    }
}
