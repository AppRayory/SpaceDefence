using System;
using SpaceDefence.Audio;
using SpaceDefence.Configs;
using SpaceDefence.Events;
using SpaceDefence.LevelCamera;
using SpaceDefence.Vfx;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Feedback
{
    public sealed class LevelFeedbackService : IInitializable, IDisposable
    {
        private const int SegmentCount = 5;
        private const float EffectHeight = 0.8f;
        private const float DamageTextHeight = 2.1f;

        private readonly IEventsService _events;
        private readonly IVfxService _vfx;
        private readonly IAudioService _audio;
        private readonly LevelCameraView _cameraView;

        public LevelFeedbackService(IEventsService events, IVfxService vfx, IAudioService audio, LevelCameraView cameraView)
        {
            _events = events;
            _vfx = vfx;
            _audio = audio;
            _cameraView = cameraView;
        }

        public void Initialize()
        {
            _events.AddListener<OnShotFiredGameEvent>(OnShotFired);
            _events.AddListener<OnModuleDamagedGameEvent>(OnModuleDamaged);
            _events.AddListener<OnModuleDestroyedGameEvent>(OnModuleDestroyed);
            _events.AddListener<OnWeakModuleExplodedGameEvent>(OnWeakModuleExploded);
            _events.AddListener<OnReactorAlarmGameEvent>(OnReactorAlarm);
            _events.AddListener<OnLevelFinishedGameEvent>(OnLevelFinished);
        }

        public void Dispose()
        {
            _events.RemoveListener<OnShotFiredGameEvent>(OnShotFired);
            _events.RemoveListener<OnModuleDamagedGameEvent>(OnModuleDamaged);
            _events.RemoveListener<OnModuleDestroyedGameEvent>(OnModuleDestroyed);
            _events.RemoveListener<OnWeakModuleExplodedGameEvent>(OnWeakModuleExploded);
            _events.RemoveListener<OnReactorAlarmGameEvent>(OnReactorAlarm);
            _events.RemoveListener<OnLevelFinishedGameEvent>(OnLevelFinished);
        }

        private void OnShotFired(OnShotFiredGameEvent message)
        {
            _audio.Play(SoundId.Shot);
        }

        private void OnModuleDamaged(OnModuleDamagedGameEvent message)
        {
            Vector3 contactPosition = message.Position - message.HitDirection * 0.5f + Vector3.up * EffectHeight;

            if (message.IsBlast)
            {
                _vfx.Play(VfxId.BlastDamage, message.Position + Vector3.up * DamageTextHeight, $"−{message.Damage}");
            }
            else
            {
                _audio.Play(SoundId.Hit);
                _vfx.Play(VfxId.ModuleHit, contactPosition);
            }

            if (message.HitPoints <= 0)
                return;

            int previousSegments = GetSegmentCount(message.HitPoints + message.Damage, message.MaxHitPoints);
            if (GetSegmentCount(message.HitPoints, message.MaxHitPoints) >= previousSegments)
                return;

            _audio.Play(SoundId.SegmentLost);
            _vfx.Play(VfxId.SegmentLost, contactPosition);
        }

        private void OnModuleDestroyed(OnModuleDestroyedGameEvent message)
        {
            bool isWeak = message.Type == ModuleType.Weak;
            _vfx.Play(isWeak ? VfxId.WeakDestroyed : VfxId.ModuleDestroyed, message.Position + Vector3.up * EffectHeight);
            if (!isWeak)
                _audio.Play(SoundId.ModuleDestroyed);
        }

        private void OnWeakModuleExploded(OnWeakModuleExplodedGameEvent message)
        {
            _vfx.Play(VfxId.BlastWave, message.Position + Vector3.up * 0.5f);
            _audio.Play(SoundId.WeakExploded);
            _cameraView.Shake();
        }

        private void OnReactorAlarm(OnReactorAlarmGameEvent message)
        {
            _audio.Play(SoundId.Alarm);
        }

        private void OnLevelFinished(OnLevelFinishedGameEvent message)
        {
            _audio.Play(message.IsVictory ? SoundId.Victory : SoundId.Defeat);
        }

        private static int GetSegmentCount(int hitPoints, int maxHitPoints)
        {
            return Mathf.CeilToInt((float)(SegmentCount * hitPoints) / maxHitPoints);
        }
    }
}
