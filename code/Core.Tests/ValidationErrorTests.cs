namespace Core.Tests
{
    using NUnit.Framework;

    //TODO: В модульных тестах не надо ставить XML комментарии, т.к. его части отдельно не вызываются, комментарии ставятся только к общим вызываемым частям (константам, например). Для самих тестов достаточно TestName.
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
