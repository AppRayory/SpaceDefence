using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.Route
{
    public sealed class RouteCurve
    {
        private const int SamplesPerSegment = 96;
        private const float CentripetalPower = 0.25f;
        private const float MinKnotStep = 0.0001f;

        private readonly Vector3[] _points;
        private readonly float[] _distances;

        public float Length => _distances[_distances.Length - 1];

        public RouteCurve(IReadOnlyList<Vector2> controlPoints)
        {
            if (controlPoints.Count < 2)
                throw new ArgumentException("A route needs at least two control points.", nameof(controlPoints));

            int segmentCount = controlPoints.Count - 1;
            _points = new Vector3[segmentCount * SamplesPerSegment + 1];
            _distances = new float[_points.Length];

            for (int segment = 0; segment < segmentCount; segment++)
            {
                Vector2 start = controlPoints[segment];
                Vector2 end = controlPoints[segment + 1];
                Vector2 before = segment > 0 ? controlPoints[segment - 1] : 2f * start - end;
                Vector2 after = segment + 2 < controlPoints.Count ? controlPoints[segment + 2] : 2f * end - start;

                for (int sample = 0; sample < SamplesPerSegment; sample++)
                    _points[segment * SamplesPerSegment + sample] = EvaluateSegment(before, start, end, after, (float)sample / SamplesPerSegment);
            }

            Vector2 last = controlPoints[controlPoints.Count - 1];
            _points[_points.Length - 1] = new Vector3(last.x, 0f, last.y);

            for (int index = 1; index < _points.Length; index++)
                _distances[index] = _distances[index - 1] + Vector3.Distance(_points[index - 1], _points[index]);
        }

        public RoutePose Evaluate(float distance)
        {
            float clampedDistance = Mathf.Clamp(distance, 0f, Length);
            int found = Array.BinarySearch(_distances, clampedDistance);
            int upper = Mathf.Clamp(found >= 0 ? found : ~found, 1, _distances.Length - 1);
            int lower = upper - 1;
            float fraction = Mathf.InverseLerp(_distances[lower], _distances[upper], clampedDistance);

            Vector3 position = Vector3.Lerp(_points[lower], _points[upper], fraction);
            Vector3 forward = Vector3.Slerp(GetTangent(lower), GetTangent(upper), fraction);
            return new RoutePose(position, forward);
        }

        private Vector3 GetTangent(int index)
        {
            int previous = Mathf.Max(index - 1, 0);
            int next = Mathf.Min(index + 1, _points.Length - 1);
            return (_points[next] - _points[previous]).normalized;
        }

        private static Vector3 EvaluateSegment(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float fraction)
        {
            float t1 = GetKnotStep(p0, p1);
            float t2 = t1 + GetKnotStep(p1, p2);
            float t3 = t2 + GetKnotStep(p2, p3);
            float t = Mathf.Lerp(t1, t2, fraction);

            Vector2 a1 = Vector2.LerpUnclamped(p0, p1, t / t1);
            Vector2 a2 = Vector2.LerpUnclamped(p1, p2, (t - t1) / (t2 - t1));
            Vector2 a3 = Vector2.LerpUnclamped(p2, p3, (t - t2) / (t3 - t2));
            Vector2 b1 = Vector2.LerpUnclamped(a1, a2, t / t2);
            Vector2 b2 = Vector2.LerpUnclamped(a2, a3, (t - t1) / (t3 - t1));
            Vector2 point = Vector2.LerpUnclamped(b1, b2, (t - t1) / (t2 - t1));
            return new Vector3(point.x, 0f, point.y);
        }

        private static float GetKnotStep(Vector2 from, Vector2 to)
        {
            return Mathf.Max(MinKnotStep, Mathf.Pow((to - from).sqrMagnitude, CentripetalPower));
        }
    }
}
