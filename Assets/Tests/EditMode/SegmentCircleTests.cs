using SpaceDefence.Projectiles;
using NUnit.Framework;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class SegmentCircleTests
    {
        [TestCase(0f, true, TestName = "Through the center")]
        [TestCase(0.999f, true, TestName = "Near the edge")]
        [TestCase(1.01f, false, TestName = "Past the edge")]
        public void TryIntersect_ChecksDistanceToCenter(float offset, bool expected)
        {
            bool hasHit = SegmentCircle.TryIntersect(new Vector3(offset, 0f, -5f), new Vector3(offset, 0f, 5f), Vector3.zero, 1f, out float _);
            Assert.AreEqual(expected, hasHit);
        }

        [Test]
        public void TryIntersect_ReturnsEntryPoint()
        {
            Assert.IsTrue(SegmentCircle.TryIntersect(new Vector3(0f, 0f, -5f), new Vector3(0f, 0f, 5f), Vector3.zero, 1f, out float fraction));
            Assert.AreEqual(0.4f, fraction, 0.0001f);
        }

        [Test]
        public void TryIntersect_StartInside_HitsAtOnce()
        {
            Assert.IsTrue(SegmentCircle.TryIntersect(Vector3.zero, Vector3.forward * 5f, Vector3.zero, 1f, out float fraction));
            Assert.AreEqual(0f, fraction);
        }

        [Test]
        public void TryIntersect_ZeroSegmentOutside_Misses()
        {
            Assert.IsFalse(SegmentCircle.TryIntersect(Vector3.right * 2f, Vector3.right * 2f, Vector3.zero, 1f, out float _));
        }

        [TestCase(-5f, -2f)]
        [TestCase(2f, 5f)]
        public void TryIntersect_CircleIsOutsideOfSegment_Misses(float start, float end)
        {
            Assert.IsFalse(SegmentCircle.TryIntersect(Vector3.forward * start, Vector3.forward * end, Vector3.zero, 1f, out float _));
        }
    }
}
