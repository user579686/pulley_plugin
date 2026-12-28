namespace Core
{
    using System.Threading.Tasks;

    //TODO: XML-comments
    public interface IPulleyBuilder
    {
        Task BuildAsync(PulleyParameters parameters);
    }
}
