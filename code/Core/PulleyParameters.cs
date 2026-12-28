namespace Core
{
    using System.Collections.Generic;

    //TODO: XML-comments
    public sealed class PulleyParameters
    {
        public const double MinMaterialThickness = 5;

        private const double DefaultOuterDiameter = 150;

        private const double DefaultHoleDiameter = 40;

        private const double DefaultThickness = 30;

        private const double DefaultGrooveWidth = 10;

        private const double DefaultGrooveDepth = 8;

        public PulleyParameters()
        {
            SetDefault();
        }

        public double OuterDiameter { get; set; }

        public double HoleDiameter { get; set; }

        public double Thickness { get; set; }

        public double GrooveWidth { get; set; }

        public double GrooveDepth { get; set; }

        public void SetDefault()
        {
            OuterDiameter = DefaultOuterDiameter;
            HoleDiameter = DefaultHoleDiameter;
            Thickness = DefaultThickness;
            GrooveWidth = DefaultGrooveWidth;
            GrooveDepth = DefaultGrooveDepth;
        }

        public IReadOnlyList<ValidationError> Validate()
        {
            var errors = new List<ValidationError>();

            //TODO: RSDN
            CheckRange(errors, nameof(OuterDiameter), "Внешний диаметр D", OuterDiameter, 80, 300);
            CheckRange(errors, nameof(HoleDiameter), "Диаметр отверстия d", HoleDiameter, 10, 70);
            CheckRange(errors, nameof(Thickness), "Толщина H", Thickness, 20, 60);
            CheckRange(errors, nameof(GrooveWidth), "Ширина паза W", GrooveWidth, 8, 20);
            CheckRange(errors, nameof(GrooveDepth), "Глубина паза h", GrooveDepth, 5, 15);

            if (!(OuterDiameter >= HoleDiameter + 20))
            {

                errors.Add(new ValidationError(nameof(OuterDiameter), "D должен быть не менее d + 20 мм"));
            }

            if (!(OuterDiameter >= (2 * GrooveDepth) + 20))
            {
                errors.Add(new ValidationError(nameof(OuterDiameter), "D должен быть не менее 2h + 20 мм"));
            }

            if (!(Thickness >= GrooveWidth + 4))
            {
                errors.Add(new ValidationError(nameof(Thickness), "H должен быть не менее W + 4 мм"));
            }

            if (!(OuterDiameter >= (2 * GrooveDepth) + HoleDiameter + (2 * MinMaterialThickness)))
            {
                errors.Add(new ValidationError(nameof(OuterDiameter), "D должен быть не менее 2h + d + 2M мм (M = 5 мм)"));
            }

            return errors;
        }

        private static void CheckRange(
            List<ValidationError> errors,
            string source,
            string title,
            double value,
            double min,
            double max)
        {
            if (!(value >= min && value <= max))
            {
                errors.Add(new ValidationError(source, $"{title} должен быть в диапазоне от {min} до {max} мм"));
            }
        }
    }
}
