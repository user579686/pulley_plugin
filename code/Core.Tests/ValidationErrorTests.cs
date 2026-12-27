namespace Core.Tests
{
    using NUnit.Framework;

    [TestFixture]
    public sealed class ValidationErrorTests
    {
        [Test]
        public void ConstructorStoresSourceAndMessage()
        {
            var error = new ValidationError("GrooveDepth", "текст");

            Assert.That(error.Source, Is.EqualTo("GrooveDepth"));
            Assert.That(error.Message, Is.EqualTo("текст"));
        }
    }
}
