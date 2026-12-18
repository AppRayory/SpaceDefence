using System.Linq;
using NUnit.Framework;
using SpaceDefence.Configs;
using SpaceDefence.Events;
using SpaceDefence.GameStates;
using SpaceDefence.UI;
using SpaceDefence.Upgrades;

namespace SpaceDefence.Tests
{
    public sealed class UpgradeStateTests
    {
        private LevelTestWorld _world;
        private FakeUIService _ui;
        private UpgradeState _state;
        private OnUpgradeOffersGameEvent _offers;
        private int _offersCount;

        [SetUp]
        public void SetUp()
        {
            _world = new LevelTestWorld();
            _ui = new FakeUIService();
            _state = new UpgradeState(_world.Upgrades, _world.Waves, _world.Projectiles, _ui, _world.Events, _world.GameStates);
            _offersCount = 0;
            _world.Events.AddListener<OnUpgradeOffersGameEvent>(OnOffers);
        }

        [TearDown]
        public void TearDown()
        {
            _world.Events.RemoveListener<OnUpgradeOffersGameEvent>(OnOffers);
            _world.Dispose();
        }

        [Test]
        public void Start_ShowsOffersForNextWave()
        {
            _state.OnStarted();

            Assert.AreEqual(1, _offersCount);
            Assert.AreEqual(_world.UpgradesConfig.OfferCount, _offers.Offers.Count);
            Assert.IsTrue(_ui.Shown.Contains(UIViewTypes.Upgrade));
        }

        [Test]
        public void Choice_LevelsUpgradeAndStartsNextWave()
        {
            _state.OnStarted();
            UpgradeId chosen = _offers.Offers[0].Setup.Id;

            _world.Events.SendMessage(new OnUpgradeChosenGameEvent(chosen));
            _state.OnFinished();

            Assert.AreEqual(1, _world.Upgrades.GetLevel(chosen));
            Assert.AreSame(_world.LevelConfig.Waves[1], _world.Waves.CurrentWave);
            Assert.AreEqual(GameStateTypes.ChainSpawnState, _world.GameStates.CurrentState);
            Assert.IsFalse(_ui.Shown.Contains(UIViewTypes.Upgrade));
        }

        [Test]
        public void ChoiceAfterFinish_IsIgnored()
        {
            _state.OnStarted();
            UpgradeId chosen = _offers.Offers[0].Setup.Id;
            _state.OnFinished();

            _world.Events.SendMessage(new OnUpgradeChosenGameEvent(chosen));

            Assert.AreEqual(0, _world.Upgrades.GetLevel(chosen));
            Assert.AreSame(_world.LevelConfig.Waves[0], _world.Waves.CurrentWave);
        }

        [Test]
        public void AllUpgradesMaxed_SkipsChoice()
        {
            MaxAllExcept(null);

            _state.OnStarted();

            Assert.AreEqual(0, _offersCount);
            Assert.AreSame(_world.LevelConfig.Waves[1], _world.Waves.CurrentWave);
            Assert.AreEqual(GameStateTypes.ChainSpawnState, _world.GameStates.CurrentState);
        }

        [Test]
        public void TwoUpgradesLeft_OffersTwoCards()
        {
            UpgradeId[] left = { UpgradeId.Ricochet, UpgradeId.CryoRounds };
            MaxAllExcept(left);

            _state.OnStarted();

            CollectionAssert.AreEquivalent(left, _offers.Offers.Select(offer => offer.Setup.Id));
        }

        [Test]
        public void ReactorShield_RefillsEveryWave()
        {
            _world.Upgrades.Apply(UpgradeId.ReactorShield);
            _world.Upgrades.Apply(UpgradeId.ReactorShield);
            _world.Upgrades.RefillShield();
            Assert.IsTrue(_world.Upgrades.TryUseShield());
            Assert.IsTrue(_world.Upgrades.TryUseShield());
            Assert.IsFalse(_world.Upgrades.TryUseShield());

            _world.Upgrades.RefillShield();

            Assert.AreEqual(2, _world.Upgrades.ShieldCharges);
        }

        [Test]
        public void OverchargeInterval_NeverDropsBelowTwo()
        {
            for (int level = 0; level < 20; level++)
                Assert.GreaterOrEqual(_world.UpgradesConfig.GetOverchargeInterval(level), 2);
        }

        private void MaxAllExcept(UpgradeId[] left)
        {
            foreach (UpgradeSetup setup in _world.UpgradesConfig.Entries)
            {
                if (left != null && left.Contains(setup.Id))
                    continue;

                for (int level = 0; level < setup.MaxLevel; level++)
                    _world.Upgrades.Apply(setup.Id);
            }
        }

        private void OnOffers(OnUpgradeOffersGameEvent message)
        {
            _offers = message;
            _offersCount++;
        }
    }
}
