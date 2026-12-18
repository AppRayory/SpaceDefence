using System.Collections.Generic;
using System.Globalization;
using SpaceDefence.Configs;
using UnityEngine;
using Random = System.Random;

namespace SpaceDefence.Upgrades
{
    public sealed class UpgradeService : IUpgradeService
    {
        private readonly UpgradesConfig _upgradesConfig;
        private readonly Dictionary<UpgradeId, int> _levels = new Dictionary<UpgradeId, int>();
        private readonly List<UpgradeSetup> _candidates = new List<UpgradeSetup>();
        private readonly List<UpgradeOffer> _offers = new List<UpgradeOffer>();
        private readonly Random _random;

        public int ShieldCharges { get; private set; }

        public UpgradeService(UpgradesConfig upgradesConfig)
        {
            _upgradesConfig = upgradesConfig;
            _random = new Random(System.Environment.TickCount);
        }

        public int GetLevel(UpgradeId id)
        {
            return _levels.TryGetValue(id, out int level) ? level : 0;
        }

        public float GetBonus(UpgradeId id)
        {
            return GetBonus(id, GetLevel(id));
        }

        public IReadOnlyList<UpgradeOffer> CreateOffers()
        {
            _candidates.Clear();
            foreach (UpgradeSetup setup in _upgradesConfig.Entries)
            {
                if (GetLevel(setup.Id) < setup.MaxLevel)
                    _candidates.Add(setup);
            }

            _offers.Clear();
            int newIndex = PickNewCandidate();
            if (newIndex >= 0)
                AddOffer(newIndex);

            while (_offers.Count < _upgradesConfig.OfferCount && _candidates.Count > 0)
                AddOffer(_random.Next(_candidates.Count));

            return _offers;
        }

        public void Apply(UpgradeId id)
        {
            UpgradeSetup setup = _upgradesConfig.GetSetup(id);
            _levels[id] = Mathf.Min(GetLevel(id) + 1, setup.MaxLevel);
        }

        public void ResetRun()
        {
            _levels.Clear();
            ShieldCharges = 0;
        }

        public void RefillShield()
        {
            ShieldCharges = GetLevel(UpgradeId.ReactorShield);
        }

        public bool TryUseShield()
        {
            if (ShieldCharges <= 0)
                return false;

            ShieldCharges--;
            return true;
        }

        private int PickNewCandidate()
        {
            int newCount = 0;
            foreach (UpgradeSetup setup in _candidates)
            {
                if (GetLevel(setup.Id) == 0)
                    newCount++;
            }

            if (newCount == 0)
                return -1;

            int pick = _random.Next(newCount);
            for (int index = 0; index < _candidates.Count; index++)
            {
                if (GetLevel(_candidates[index].Id) != 0)
                    continue;

                if (pick == 0)
                    return index;

                pick--;
            }

            return -1;
        }

        private void AddOffer(int candidateIndex)
        {
            UpgradeSetup setup = _candidates[candidateIndex];
            _candidates.RemoveAt(candidateIndex);
            int level = GetLevel(setup.Id);
            _offers.Add(new UpgradeOffer(setup, level, FormatDescription(setup, level + 1)));
        }

        private float GetBonus(UpgradeId id, int level)
        {
            return _upgradesConfig.GetSetup(id).Step * level;
        }

        private string FormatDescription(UpgradeSetup setup, int nextLevel)
        {
            switch (setup.Id)
            {
                case UpgradeId.RapidFire:
                case UpgradeId.HeavyPlasma:
                case UpgradeId.ChainReaction:
                case UpgradeId.WeakSpotScanner:
                case UpgradeId.CryoRounds:
                    return Format(setup.Description, setup.Step * 100f, 0f);
                case UpgradeId.SpreadShot:
                    return Format(setup.Description, setup.Step * 2f, 0f);
                case UpgradeId.Overcharge:
                    return Format(setup.Description, _upgradesConfig.GetOverchargeInterval(nextLevel), _upgradesConfig.PowerShotDamage);
                default:
                    return Format(setup.Description, setup.Step, 0f);
            }
        }

        private static string Format(string format, float value, float extra)
        {
            return string.Format(CultureInfo.InvariantCulture, format, value, extra);
        }
    }
}
