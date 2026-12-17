namespace SpaceDefence.Route
{
    public interface IRouteService
    {
        float Length { get; }

        float ReactorDistance { get; }

        RoutePose Evaluate(float distance);
    }
}
