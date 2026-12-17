using System;
using MoonChain.LevelCamera;
using MoonChain.Turret;
using MoonChain.Updater;
using UnityEngine;

namespace MoonChain.Installers
{
    [Serializable]
    public sealed class LevelMonoServicesSettings
    {
        public UpdaterService UpdaterService;
        public LevelCameraView CameraView;
        public TurretView TurretView;
        public Transform ModulesRoot;
        public Transform ProjectilesRoot;
    }
}
