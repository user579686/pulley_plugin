namespace Core
{
    using System;

    //TODO: XML-comments
    public sealed class Builder
    {
        private readonly PulleyParameters _parameters;

        private readonly IKompasWrapper _wrapper;

        public Builder(PulleyParameters parameters, IKompasWrapper wrapper)
        {
            _parameters = parameters ?? throw new ArgumentNullException(nameof(parameters));
            _wrapper = wrapper ?? throw new ArgumentNullException(nameof(wrapper));
        }

        public void BuildPulley()
        {
            if (_parameters.Validate().Count > 0)
            {
                throw new InvalidOperationException("Параметры шкива некорректны, построение отменено.");
            }

            _wrapper.CreateDocument();
            _wrapper.BuildPulleyGeometry(_parameters);
            _wrapper.FinishModel();
        }

        public void SaveModel(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не задан.", nameof(filePath));
            }

            _wrapper.SaveModel(filePath);
        }
    }
}
