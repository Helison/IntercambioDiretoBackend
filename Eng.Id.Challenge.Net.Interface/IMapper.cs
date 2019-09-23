namespace Eng.Id.Challenge.Net.Interface
{
    public interface IMapper
    {
        TDestination Map<TDestination>(object source);
    }
}