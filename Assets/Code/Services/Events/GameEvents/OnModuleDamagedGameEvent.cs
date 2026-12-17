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
        public readonly Vector3 Position;
        public readonly Vector3 HitDirection;
        public readonly bool IsBlast;
        public readonly bool IsSegmentLost;

        public OnModuleDamagedGameEvent(
            int index,
            ModuleType type,
            int damage,
            int hitPoints,
            Vector3 position,
            Vector3 hitDirection,
            bool isBlast,
            bool isSegmentLost)
        {
            Index = index;
            Type = type;
            Damage = damage;
            HitPoints = hitPoints;
            Position = position;
            HitDirection = hitDirection;
            IsBlast = isBlast;
            IsSegmentLost = isSegmentLost;
        }
    }
}
