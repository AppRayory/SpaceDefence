using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Upgrades;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class UpgradeTests
    {
        private LevelTestWorld _world;

        [SetUp]
        public void SetUp()
        {
            _world = new LevelTestWorld();
        }

        [TearDown]
        public void TearDown()
        {
            _world.Dispose();
        }

        [Test]
        public void Waves_GrowByTwoRobots()
        {
            IReadOnlyList<WaveSetup> waves = _world.LevelConfig.Waves;

            Assert.AreEqual(7, waves[0].Chain.Length);
            for (int wave = 1; wave < waves.Count; wave++)
                Assert.AreEqual(waves[wave - 1].Chain.Length + 2, waves[wave].Chain.Length);
        }

        [Test]
        public void Waves_AreOneMoreThanCards()
        {
            Assert.AreEqual(_world.UpgradesConfig.Entries.Count + 1, _world.LevelConfig.Waves.Count);
        }

        [Test]
        public void TakingNewCardEachWave_CollectsAllCards()
        {
            for (int choice = 0; choice < _world.LevelConfig.Waves.Count - 1; choice++)
            {
                UpgradeOffer fresh = _world.Upgrades.CreateOffers().First(offer => offer.Level == 0);
                _world.Upgrades.Apply(fresh.Setup.Id);
            }

            foreach (UpgradeSetup setup in _world.UpgradesConfig.Entries)
                Assert.AreEqual(1, _world.Upgrades.GetLevel(setup.Id), setup.Title);
        }

        [Test]
        public void NextWave_SpawnsItsChain()
        {
            _world.StartWave(1);

            Assert.AreEqual(_world.LevelConfig.Waves[1].Chain.Length, _world.Chain.AliveModules.Count);
        }

        [Test]
        public void Offers_AreDistinctAndSkipMaxedUpgrades()
        {
            UpgradeSetup maxed = _world.UpgradesConfig.GetSetup(UpgradeId.RapidFire);
            for (int level = 0; level < maxed.MaxLevel; level++)
                _world.Upgrades.Apply(UpgradeId.RapidFire);

            for (int attempt = 0; attempt < 20; attempt++)
            {
                List<UpgradeId> offered = _world.Upgrades.CreateOffers().Select(offer => offer.Setup.Id).ToList();

                Assert.AreEqual(_world.UpgradesConfig.OfferCount, offered.Count);
                Assert.AreEqual(offered.Count, offered.Distinct().Count());
                CollectionAssert.DoesNotContain(offered, UpgradeId.RapidFire);
            }
        }

        [Test]
        public void Offers_DescribeWhatNextLevelGives()
        {
            foreach (UpgradeSetup setup in _world.UpgradesConfig.Entries)
            {
                if (setup.Id != UpgradeId.CryoRounds && setup.Id != UpgradeId.Overcharge)
                {
                    for (int level = 0; level < setup.MaxLevel; level++)
                        _world.Upgrades.Apply(setup.Id);
                }
            }

            _world.Upgrades.Apply(UpgradeId.Overcharge);
            List<UpgradeOffer> offers = _world.Upgrades.CreateOffers().ToList();
            UpgradeOffer cryo = offers.First(offer => offer.Setup.Id == UpgradeId.CryoRounds);
            UpgradeOffer overcharge = offers.First(offer => offer.Setup.Id == UpgradeId.Overcharge);

            StringAssert.Contains("15%", cryo.Description);
            StringAssert.Contains(_world.UpgradesConfig.GetOverchargeInterval(2).ToString(), overcharge.Description);
            Assert.AreEqual(1, overcharge.Level);
        }

        [Test]
        public void ResetRun_ClearsUpgradesAndShield()
        {
            _world.Upgrades.Apply(UpgradeId.HeavyPlasma);
            _world.Upgrades.Apply(UpgradeId.ReactorShield);
            _world.Upgrades.RefillShield();

            _world.Upgrades.ResetRun();

            Assert.AreEqual(0, _world.Upgrades.GetLevel(UpgradeId.HeavyPlasma));
            Assert.AreEqual(0, _world.Upgrades.ShieldCharges);
        }

        [Test]
        public void HeavyPlasma_AddsQuarterDamageOverShots()
        {
            _world.Upgrades.Apply(UpgradeId.HeavyPlasma);
            ModuleInstance head = _world.Chain.Modules[0];

            for (int shot = 0; shot < 4; shot++)
                FireAt(head, 3f);

            Assert.AreEqual(head.MaxHitPoints - 5, head.HitPoints);
        }

        [Test]
        public void WeakSpotScanner_DoublesDamageToWeakModule()
        {
            _world.Upgrades.Apply(UpgradeId.WeakSpotScanner);
            ModuleInstance weak = _world.Chain.Modules.First(module => module.Setup.Type == ModuleType.Weak);

            FireAcross(weak);

            Assert.AreEqual(weak.MaxHitPoints - 2, weak.HitPoints);
        }

        [Test]
        public void ChainReaction_RaisesBlastDamage()
        {
            _world.Upgrades.Apply(UpgradeId.ChainReaction);
            ModuleInstance weak = _world.Chain.Modules.First(module => module.Setup.Type == ModuleType.Weak);
            int blastDamage = Mathf.RoundToInt(weak.Setup.NeighbourBlastDamage * (1f + _world.Upgrades.GetBonus(UpgradeId.ChainReaction)));

            _world.Damage(weak.Index, weak.MaxHitPoints);

            ModuleInstance neighbour = _world.Chain.Modules[weak.Index + 1];
            Assert.AreEqual(neighbour.MaxHitPoints - blastDamage, neighbour.HitPoints);
        }

        [Test]
        public void PiercingShot_DamagesTwoModulesInLine()
        {
            _world.Upgrades.Apply(UpgradeId.PiercingShot);
            ModuleInstance head = _world.Chain.Modules[0];
            ModuleInstance next = _world.Chain.Modules[1];
            Vector3 direction = (head.Position - next.Position).normalized;
            _world.Damage(2, _world.Chain.Modules[2].MaxHitPoints);

            _world.Projectiles.Spawn(ProjectileType.Plasma, next.Position - direction * _world.LevelConfig.ModuleSpacing, direction, false);
            for (int frame = 0; frame < 20; frame++)
                _world.Projectiles.OnUpdate(0.02f);

            Assert.AreEqual(head.MaxHitPoints - 1, head.HitPoints);
            Assert.AreEqual(next.MaxHitPoints - 1, next.HitPoints);
        }

        [Test]
        public void Ricochet_BouncesToOneMoreModule()
        {
            _world.Upgrades.Apply(UpgradeId.Ricochet);
            ModuleInstance head = _world.Chain.Modules[0];
            ModuleInstance neighbour = _world.Chain.Modules[1];
            Vector3 side = Vector3.Cross(Vector3.up, (head.Position - neighbour.Position).normalized);

            _world.Projectiles.Spawn(ProjectileType.Plasma, head.Position - side * 3f, side, false);
            for (int frame = 0; frame < 30; frame++)
                _world.Projectiles.OnUpdate(0.02f);

            int damaged = _world.Chain.Modules.Count(module => module.HitPoints < module.MaxHitPoints);
            Assert.AreEqual(head.MaxHitPoints - 1, head.HitPoints);
            Assert.AreEqual(2, damaged);
        }

        [Test]
        public void Ricochet_FallsBackToNeighbourWhenAlone()
        {
            _world.Upgrades.Apply(UpgradeId.Ricochet);
            for (int index = 2; index < _world.Chain.Modules.Count; index++)
                _world.Damage(index, _world.Chain.Modules[index].MaxHitPoints);

            ModuleInstance head = _world.Chain.Modules[0];
            ModuleInstance neighbour = _world.Chain.Modules[1];
            Vector3 side = Vector3.Cross(Vector3.up, (head.Position - neighbour.Position).normalized);

            _world.Projectiles.Spawn(ProjectileType.Plasma, head.Position - side * 3f, side, false);
            for (int frame = 0; frame < 30; frame++)
                _world.Projectiles.OnUpdate(0.02f);

            Assert.AreEqual(neighbour.MaxHitPoints - 1, neighbour.HitPoints);
        }

        [Test]
        public void LaterWaves_HaveTougherFasterRobots()
        {
            IReadOnlyList<WaveSetup> waves = _world.LevelConfig.Waves;
            for (int wave = 1; wave < waves.Count; wave++)
            {
                Assert.Greater(waves[wave].HitPointsMultiplier, waves[wave - 1].HitPointsMultiplier);
                Assert.AreEqual(waves[wave - 1].SpeedMultiplier + 0.1f, waves[wave].SpeedMultiplier, 0.001f);
            }

            _world.StartWave(waves.Count - 1);
            ModuleInstance head = _world.Chain.Modules[0];
            Assert.AreEqual(Mathf.RoundToInt(head.Setup.MaxHitPoints * waves[waves.Count - 1].HitPointsMultiplier), head.HitPoints);

            _world.Chain.SetMoving(true);
            float start = _world.Chain.LeadDistance;
            _world.Chain.OnUpdate(1f);
            Assert.AreEqual(_world.LevelConfig.ChainSpeed * 2f, _world.Chain.LeadDistance - start, 0.001f);
        }

        [Test]
        public void CryoRounds_SlowTheChain()
        {
            _world.Chain.SetMoving(true);
            float start = _world.Chain.LeadDistance;
            _world.Chain.OnUpdate(1f);
            float normalStep = _world.Chain.LeadDistance - start;

            _world.Upgrades.Apply(UpgradeId.CryoRounds);
            FireAt(_world.Chain.Modules[0], 3f);
            start = _world.Chain.LeadDistance;
            _world.Chain.OnUpdate(1f);

            Assert.AreEqual(normalStep * (1f - _world.Upgrades.GetBonus(UpgradeId.CryoRounds)), _world.Chain.LeadDistance - start, 0.001f);
        }

        private void FireAcross(ModuleInstance module)
        {
            Vector3 along = (_world.Chain.Modules[module.Index - 1].Position - module.Position).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, along);
            _world.Projectiles.Spawn(ProjectileType.Plasma, module.Position - side * 3f, side, false);
            for (int frame = 0; frame < 20 && _world.Projectiles.ActiveCount > 0; frame++)
                _world.Projectiles.OnUpdate(0.02f);
        }

        private void FireAt(ModuleInstance module, float distance)
        {
            _world.Projectiles.Spawn(ProjectileType.Plasma, module.Position + Vector3.back * distance, Vector3.forward, false);
            for (int frame = 0; frame < 20 && _world.Projectiles.ActiveCount > 0; frame++)
                _world.Projectiles.OnUpdate(0.02f);
        }
    }
}
