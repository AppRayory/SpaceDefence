using System;

namespace SpaceDefence.Events
{
    public interface IEventsService
    {
        void AddListener<T>(Action<T> listener) where T : struct, IGameEventsData;

        void RemoveListener<T>(Action<T> listener) where T : struct, IGameEventsData;

        void SendMessage<T>(T message) where T : struct, IGameEventsData;
    }
}
