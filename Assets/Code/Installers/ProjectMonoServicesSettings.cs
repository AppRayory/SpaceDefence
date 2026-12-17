using System;
using SpaceDefence.Audio;
using SpaceDefence.UI;
using UnityEngine;

namespace SpaceDefence.Installers
{
    [Serializable]
    public sealed class ProjectMonoServicesSettings
    {
        public UIService UIService;
        public AudioService AudioService;
        public Transform VfxRoot;
    }
}
