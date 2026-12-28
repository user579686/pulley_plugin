namespace Core.Tests
{
    using System.Linq;

    using NUnit.Framework;

    //TODO: В модульных тестах не надо ставить XML комментарии, т.к. его части отдельно не вызываются, комментарии ставятся только к общим вызываемым частям (константам, например). Для самих тестов достаточно TestName.
    [TestFixture]
    public sealed class PulleyParametersTests
    {
        [Test]
        public void NewParametersHaveDefaultValuesAndAreValid()
        {
            var parameters = new PulleyParameters();

            Assert.That(parameters.OuterDiameter, Is.EqualTo(150));
            Assert.That(parameters.HoleDiameter, Is.EqualTo(40));
            Assert.That(parameters.Thickness, Is.EqualTo(30));
            Assert.That(parameters.GrooveWidth, Is.EqualTo(10));
            Assert.That(parameters.GrooveDepth, Is.EqualTo(8));
            Assert.That(parameters.Validate(), Is.Empty);
        }

        [Test]
        public void SetDefaultRestoresDefaultValues()
        {
            var parameters = new PulleyParameters { OuterDiameter = 200, HoleDiameter = 20 };

            parameters.SetDefault();

            Assert.That(parameters.OuterDiameter, Is.EqualTo(150));
            Assert.That(parameters.HoleDiameter, Is.EqualTo(40));
        }

        [TestCase(80.0, true)]
        [TestCase(300.0, true)]
        [TestCase(79.9, false)]
        [TestCase(300.1, false)]
        public void OuterDiameterRangeBoundariesAreInclusive(double value, bool isValid)
        {
            var parameters = new PulleyParameters { OuterDiameter = value, HoleDiameter = 10, GrooveDepth = 5 };

            var errors = parameters.Validate();

            Assert.That(
                errors.Any(error => error.Source == nameof(PulleyParameters.OuterDiameter) && error.Message.Contains("диапазоне")),
                Is.EqualTo(!isValid));
        }

        [TestCase(10.0, true)]
        [TestCase(70.0, true)]
        [TestCase(9.9, false)]
        [TestCase(70.1, false)]
        public void HoleDiameterRangeBoundariesAreInclusive(double value, bool isValid)
        {
            var parameters = new PulleyParameters { HoleDiameter = value, OuterDiameter = 300, GrooveDepth = 5 };

            var errors = parameters.Validate();

            Assert.That(
                errors.Any(error => error.Source == nameof(PulleyParameters.HoleDiameter)),
                Is.EqualTo(!isValid));
        }

        [TestCase(20.0, true)]
        [TestCase(60.0, true)]
        [TestCase(19.9, false)]
        [TestCase(60.1, false)]
        public void ThicknessRangeBoundariesAreInclusive(double value, bool isValid)
        {
            var parameters = new PulleyParameters { Thickness = value, GrooveWidth = 8 };

            var errors = parameters.Validate();

            Assert.That(
                errors.Any(error => error.Source == nameof(PulleyParameters.Thickness) && error.Message.Contains("диапазоне")),
                Is.EqualTo(!isValid));
        }

        [TestCase(8.0, true)]
        [TestCase(20.0, true)]
        [TestCase(7.9, false)]
        [TestCase(20.1, false)]
        public void GrooveWidthRangeBoundariesAreInclusive(double value, bool isValid)
        {
            var parameters = new PulleyParameters { GrooveWidth = value, Thickness = 60 };

            var errors = parameters.Validate();

            Assert.That(
                errors.Any(error => error.Source == nameof(PulleyParameters.GrooveWidth)),
                Is.EqualTo(!isValid));
        }

        [TestCase(5.0, true)]
        [TestCase(15.0, true)]
        [TestCase(4.9, false)]
        [TestCase(15.1, false)]
        public void GrooveDepthRangeBoundariesAreInclusive(double value, bool isValid)
        {
            var parameters = new PulleyParameters { GrooveDepth = value, OuterDiameter = 300, HoleDiameter = 10 };

            var errors = parameters.Validate();

            Assert.That(
                errors.Any(error => error.Source == nameof(PulleyParameters.GrooveDepth)),
                Is.EqualTo(!isValid));
        }

        [Test]
        public void NotANumberIsReported()
        {
            var parameters = new PulleyParameters { OuterDiameter = double.NaN };

            var errors = parameters.Validate();

            Assert.That(errors.Any(error => error.Source == nameof(PulleyParameters.OuterDiameter)), Is.True);
        }

        [Test]
        public void OuterDiameterMustBeAtLeastHolePlusTwenty()
        {
            var tooSmall = new PulleyParameters { OuterDiameter = 59, HoleDiameter = 40, GrooveDepth = 5 };
            var boundary = new PulleyParameters { OuterDiameter = 60, HoleDiameter = 40, GrooveDepth = 5 };

            Assert.That(tooSmall.Validate().Any(error => error.Message == "D должен быть не менее d + 20 мм"), Is.True);
            Assert.That(boundary.Validate().Any(error => error.Message == "D должен быть не менее d + 20 мм"), Is.False);
        }

        [Test]
        public void OuterDiameterMustBeAtLeastTwoDepthPlusTwenty()
        {
            var tooSmall = new PulleyParameters { OuterDiameter = 49, HoleDiameter = 10, GrooveDepth = 15 };
            var boundary = new PulleyParameters { OuterDiameter = 50, HoleDiameter = 10, GrooveDepth = 15 };

            Assert.That(tooSmall.Validate().Any(error => error.Message == "D должен быть не менее 2h + 20 мм"), Is.True);
            Assert.That(boundary.Validate().Any(error => error.Message == "D должен быть не менее 2h + 20 мм"), Is.False);
        }

        [Test]
        public void ThicknessMustBeAtLeastWidthPlusFour()
        {
            var tooSmall = new PulleyParameters { Thickness = 13, GrooveWidth = 10 };
            var boundary = new PulleyParameters { Thickness = 14, GrooveWidth = 10 };

            Assert.That(tooSmall.Validate().Any(error => error.Message == "H должен быть не менее W + 4 мм"), Is.True);
            Assert.That(boundary.Validate().Any(error => error.Message == "H должен быть не менее W + 4 мм"), Is.False);
        }

        [Test]
        public void MaterialRuleIsCheckedSeparately()
        {
            var tooSmall = new PulleyParameters { OuterDiameter = 109, HoleDiameter = 70, GrooveDepth = 15, GrooveWidth = 8, Thickness = 20 };
            var boundary = new PulleyParameters { OuterDiameter = 110, HoleDiameter = 70, GrooveDepth = 15, GrooveWidth = 8, Thickness = 20 };

            var errors = tooSmall.Validate();

            Assert.That(errors.Count, Is.EqualTo(1));
            Assert.That(errors[0].Source, Is.EqualTo(nameof(PulleyParameters.OuterDiameter)));
            Assert.That(errors[0].Message, Is.EqualTo("D должен быть не менее 2h + d + 2M мм (M = 5 мм)"));
            Assert.That(boundary.Validate(), Is.Empty);
        }

        [Test]
        public void MaximumValuesAreValid()
        {
            var parameters = new PulleyParameters
            {
                OuterDiameter = 300,
                HoleDiameter = 70,
                Thickness = 60,
                GrooveWidth = 20,
                GrooveDepth = 15,
            };

            Assert.That(parameters.Validate(), Is.Empty);
        }
    }
}
