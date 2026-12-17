using SpaceDefence.Configs;
using UnityEngine;

namespace SpaceDefence.Events
{
    public readonly struct OnModuleDamagedGameEvent : IGameEventsData
    {
        public readonly int Index;
        public readonly ModuleType Type;
        public readonly int Damage;
        public readonly int HitPoints;
        public readonly int MaxHitPoints;
        public readonly Vector3 Position;
        public readonly Vector3 HitDirection;
        public readonly bool IsBlast;

        public OnModuleDamagedGameEvent(
            int index,
            ModuleType type,
            int damage,
            int hitPoints,
            int maxHitPoints,
            Vector3 position,
            Vector3 hitDirection,
            bool isBlast)
        {
            Index = index;
            Type = type;
            Damage = damage;
            HitPoints = hitPoints;
            MaxHitPoints = maxHitPoints;
            Position = position;
            HitDirection = hitDirection;
            IsBlast = isBlast;
        }
    }
}
