using SpaceDefence.Configs;
using SpaceDefence.Route;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class RouteCurveTests
    {
        private const float Step = 0.1f;

        private RouteCurve _curve;

        [SetUp]
        public void SetUp()
        {
            LevelConfig config = AssetDatabase.LoadAssetAtPath<LevelConfig>($"Assets/Configs/{LevelConfig.CONFIG_NAME}.asset");
            _curve = new RouteCurve(config.RoutePoints);
        }

        [Test]
        public void Length_MatchesDesign()
        {
            Assert.AreEqual(59.85f, _curve.Length, 0.1f);
        }

        [Test]
        public void Evaluate_MovesWithUniformSpeed()
        {
            for (float distance = 0f; distance + Step < _curve.Length; distance += Step)
            {
                float moved = Vector3.Distance(_curve.Evaluate(distance).Position, _curve.Evaluate(distance + Step).Position);
                Assert.AreEqual(Step, moved, Step * 0.02f, $"At {distance} m");
            }
        }

        [Test]
        public void Evaluate_ClampsToRouteEnds()
        {
            Assert.AreEqual(new Vector3(-13f, 0f, 31f), _curve.Evaluate(-5f).Position);
            Assert.AreEqual(new Vector3(-1.75f, 0f, -4.7f), _curve.Evaluate(500f).Position);
        }
    }
}
