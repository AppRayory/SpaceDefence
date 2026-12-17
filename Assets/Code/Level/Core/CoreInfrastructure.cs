using SpaceDefence.Audio;
using SpaceDefence.Chain;
using SpaceDefence.Outcome;
using SpaceDefence.PlayerInput;
using SpaceDefence.Projectiles;
using SpaceDefence.Turret;
using SpaceDefence.Updater;
using SpaceDefence.Vfx;

namespace SpaceDefence.Core
{
    public sealed class CoreInfrastructure : ICoreInfrastructure
    {
        private readonly IUpdaterService _updater;
        private readonly LevelInputService _input;
        private readonly ChainSpawnService _chain;
        private readonly TurretService _turret;
        private readonly ProjectileService _projectiles;
        private readonly LevelOutcomeService _outcome;
        private readonly IVfxService _vfx;
        private readonly IAudioService _audio;

        public CoreInfrastructure(
            IUpdaterService updater,
            LevelInputService input,
            ChainSpawnService chain,
            TurretService turret,
            ProjectileService projectiles,
            LevelOutcomeService outcome,
            IVfxService vfx,
            IAudioService audio)
        {
            _updater = updater;
            _input = input;
            _chain = chain;
            _turret = turret;
            _projectiles = projectiles;
            _outcome = outcome;
            _vfx = vfx;
            _audio = audio;
        }

        public void Initialize()
        {
            _chain.Initialize();
            _projectiles.Initialize();

            _updater.Register(_input);
            _updater.Register(_chain);
            _updater.Register(_outcome);
            _updater.Register(_turret);
            _updater.Register(_projectiles);
        }

        public void ResetLevel()
        {
            _projectiles.DespawnAll();
            _chain.DespawnAll();
            _vfx.StopAll();
            _audio.StopAll();
            _turret.ResetFire();
            _outcome.ResetOutcome();
        }
    }
}
