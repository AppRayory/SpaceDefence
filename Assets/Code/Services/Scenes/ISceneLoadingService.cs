namespace SpaceDefence.Scenes
{
    public interface ISceneLoadingService
    {
        bool IsLoading { get; }

        void LoadScene(ScenesTypes scene);
    }
}
