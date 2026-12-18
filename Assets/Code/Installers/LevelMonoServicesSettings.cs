using System;
using SpaceDefence.Environment;
using SpaceDefence.LevelCamera;
using SpaceDefence.Turret;
using SpaceDefence.Updater;
using UnityEngine;

namespace SpaceDefence.Installers
{
    [Serializable]
    public sealed class LevelMonoServicesSettings
    {
        public UpdaterService UpdaterService;
        public LevelCameraView CameraView;
        public TurretView TurretView;
        public Transform ModulesRoot;
        public Transform ProjectilesRoot;
        public ObstacleView[] Obstacles;
    }
}
