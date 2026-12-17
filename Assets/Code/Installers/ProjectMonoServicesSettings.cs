using System;
using MoonChain.Audio;
using MoonChain.UI;
using UnityEngine;

namespace MoonChain.Installers
{
    [Serializable]
    public sealed class ProjectMonoServicesSettings
    {
        public UIService UIService;
        public AudioService AudioService;
        public Transform VfxRoot;
    }
}
