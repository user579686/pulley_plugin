namespace Core
{
    //TODO: XML-comments
    public interface IKompasWrapper
    {
        void CreateDocument();

        void BuildPulleyGeometry(PulleyParameters pulley);

        void FinishModel();

        void SaveModel(string filePath);
    }
}
