using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.Configs
{
    [CreateAssetMenu(menuName = "SpaceDefence/Level Config", fileName = CONFIG_NAME)]
    public sealed class LevelConfig : ScriptableObject
    {
        public const string CONFIG_NAME = "LevelConfig";

        [Tooltip("Route control points on the ground, X and Z in meters, from the start to the reactor.")]
        [SerializeField] private Vector2[] _routePoints = Array.Empty<Vector2>();

        [Tooltip("Waves in the order they come. The level is won when the last wave is destroyed.")]
        [SerializeField] private WaveSetup[] _waves = Array.Empty<WaveSetup>();

        [Tooltip("Chain speed, meters per second.")]
        [SerializeField, Min(0f)] private float _chainSpeed = 0.8f;

        [Tooltip("Distance between neighbour modules along the route, meters.")]
        [SerializeField, Min(0.1f)] private float _moduleSpacing = 1.5f;

        [Tooltip("Route distance of the tunnel mouth the chain rolls out of, meters.")]
        [SerializeField, Min(0f)] private float _tunnelExitDistance = 9f;

        [Tooltip("Chain speed while it rolls out of the tunnel, meters per second.")]
        [SerializeField, Min(0f)] private float _entrySpeed = 6f;

        [Tooltip("Route distance where the first module stops after rolling out of the tunnel, meters.")]
        [SerializeField, Min(0f)] private float _startHeadDistance = 26f;

        [Tooltip("A module reaches the reactor this far before the end of the route, meters.")]
        [SerializeField, Min(0f)] private float _reactorStopOffset = 1.2f;

        [Tooltip("The alarm starts when the first module is this close to the reactor, meters.")]
        [SerializeField, Min(0f)] private float _dangerStartDistance = 6f;

        [Tooltip("The alarm is at full strength at this distance, meters.")]
        [SerializeField, Min(0f)] private float _dangerFullDistance = 3f;

        [Tooltip("On the first launch the chain waits for the first touch.")]
        [SerializeField] private bool _waitForFirstTouch = true;

        public IReadOnlyList<Vector2> RoutePoints => _routePoints;
        public IReadOnlyList<WaveSetup> Waves => _waves;
        public float ChainSpeed => _chainSpeed;
        public float ModuleSpacing => _moduleSpacing;
        public float TunnelExitDistance => _tunnelExitDistance;
        public float EntrySpeed => _entrySpeed;
        public float SpawnHeadDistance => _tunnelExitDistance - _moduleSpacing;
        public float StartHeadDistance => _startHeadDistance;
        public float ReactorStopOffset => _reactorStopOffset;
        public float DangerStartDistance => _dangerStartDistance;
        public float DangerFullDistance => _dangerFullDistance;
        public bool WaitForFirstTouch => _waitForFirstTouch;
    }
}
