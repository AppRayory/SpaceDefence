using SpaceDefence.Configs;

namespace SpaceDefence.Route
{
    public sealed class RouteService : IRouteService
    {
        private readonly RouteCurve _curve;

        public float Length => _curve.Length;
        public float ReactorDistance { get; }

        public RouteService(LevelConfig levelConfig)
        {
            _curve = new RouteCurve(levelConfig.RoutePoints);
            ReactorDistance = _curve.Length - levelConfig.ReactorStopOffset;
        }

        public RoutePose Evaluate(float distance)
        {
            return _curve.Evaluate(distance);
        }
    }
}
