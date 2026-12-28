namespace Core.Tests
{
    using System;
    using System.Collections.Generic;

    using NUnit.Framework;

    //TODO: ? ????????? ?????? ?? ???? ??????? XML ???????????, ?.?. ??? ????? ???????? ?? ??????????, ??????????? ???????? ?????? ? ????? ?????????? ?????? (??????????, ????????). ??? ????? ?????? ?????????? TestName.
    [TestFixture]
    public sealed class BuilderTests
    {
        [Test]
        public void ConstructorRejectsNullParameters()
        {
            Assert.Throws<ArgumentNullException>(() => new Builder(null!, new FakeWrapper()));
        }

        [Test]
        public void ConstructorRejectsNullWrapper()
        {
            Assert.Throws<ArgumentNullException>(() => new Builder(new PulleyParameters(), null!));
        }

        [Test]
        public void BuildPulleyCallsWrapperInOrder()
        {
            var parameters = new PulleyParameters();
            var wrapper = new FakeWrapper();

            new Builder(parameters, wrapper).BuildPulley();

            Assert.That(wrapper.Calls, Is.EqualTo(new[] { "CreateDocument", "BuildPulleyGeometry", "FinishModel" }));
            Assert.That(wrapper.Pulley, Is.SameAs(parameters));
        }

        [Test]
        public void BuildPulleyRefusesIncorrectParameters()
        {
            var wrapper = new FakeWrapper();
            var builder = new Builder(new PulleyParameters { OuterDiameter = 10 }, wrapper);

            Assert.Throws<InvalidOperationException>(() => builder.BuildPulley());
            Assert.That(wrapper.Calls, Is.Empty);
        }

        [Test]
        public void SaveModelRejectsEmptyPath()
        {
            var builder = new Builder(new PulleyParameters(), new FakeWrapper());

            Assert.Throws<ArgumentException>(() => builder.SaveModel("   "));
        }

        [Test]
        public void SaveModelPassesPathToWrapper()
        {
            var wrapper = new FakeWrapper();
            var builder = new Builder(new PulleyParameters(), wrapper);

            builder.SaveModel("C:\\models\\pulley.m3d");

            Assert.That(wrapper.SavedPath, Is.EqualTo("C:\\models\\pulley.m3d"));
        }

        //TODO: RSDN
        private sealed class FakeWrapper : IKompasWrapper
        {
            private readonly List<string> _calls = new List<string>();

            public IReadOnlyList<string> Calls => _calls;

            public PulleyParameters? Pulley { get; private set; }

            public string? SavedPath { get; private set; }

            public void CreateDocument()
            {
                _calls.Add("CreateDocument");
            }

            public void BuildPulleyGeometry(PulleyParameters pulley)
            {
                _calls.Add("BuildPulleyGeometry");
                Pulley = pulley;
            }

            public void FinishModel()
            {
                _calls.Add("FinishModel");
            }

            public void SaveModel(string filePath)
            {
                _calls.Add("SaveModel");
                SavedPath = filePath;
            }
        }
    }
}
