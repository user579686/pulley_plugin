namespace Core
{
    using System.Threading.Tasks;

    public interface IPulleyBuilder
    {
        Task BuildAsync(PulleyParameters parameters);
    }
}
