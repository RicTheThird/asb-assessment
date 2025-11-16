using Moq;
using recruit_dotnetframework.Contracts;
using recruit_dotnetframework.Domain;
using recruit_dotnetframework.Repository.Card;
using recruit_dotnetframework.Services;

namespace recruit_dotnetframework.Tests
{
    [TestFixture]
    public class CardServiceTests
    {
        private Mock<ICardRepository> _repositoryMock;
        private CardService _cardService;

        [SetUp]
        public void SetUp()
        {
            _repositoryMock = new Mock<ICardRepository>();

            _cardService = new CardService(
                _repositoryMock.Object);
        }

        [Test]
        public void Save_WithValidCard_ShouldTokenize_Save_AndReturnResponse()
        {
            // Arrange
            var request = new CardRequest
            {
                Number = "4111111111111111",
                Expiry = "12/27",
                Cvc = "123"
            };

            // Act
            var result = _cardService.Save(request);

            Assert.Multiple(() =>
            {
                // Assert
                Assert.That(result.TokenId, Is.EqualTo("card_tok_visa_1111"));
                Assert.That(result.Brand, Is.EqualTo("Visa"));
            });

            _repositoryMock.Verify(r => r.Save(It.IsAny<CardToken>()), Times.Once);
        }

        [TestCase(
            "123",
            "12/27",
            "123",
            false,
            true,
            true,
            true,
            TestName = "Save_InvalidNumber_Throws")]
        [TestCase(
            "4111111111111111",
            "13/99",
            "123",
            true,
            false,
            false,
            true,
            TestName = "Save_InvalidExpiry_Throws")]
        [TestCase(
            "4111111111111111",
            "12/27",
            "12",
            true,
            true,
            true,
            false,
            TestName = "Save_InvalidCvc_Throws")]
        public void Save_InvalidInputs_ShouldThrowCardProcessingException_AndNotTokenizeOrSave(
            string number,
            string expiry,
            string cvc,
            bool isNumberValid,
            bool canParseExpiry,
            bool isExpiryValid,
            bool isCvcValid)
        {
            // Arrange
            var request = new CardRequest
            {
                Number = number,
                Expiry = expiry,
                Cvc = cvc
            };

            // Assert
            Assert.Throws<CardProcessingException>(() => _cardService.Save(request));
            _repositoryMock.Verify(r => r.Save(It.IsAny<CardToken>()), Times.Never);
        }

        [TestCase(
            "4111111111111111",
            "12/27",
            "123",
            true,
            true,
            true,
            true,
            "Visa",
            TestName = "Validate_AllValid_ReturnsAllTrue")]
        [TestCase(
            "4111111111111111",
            "invalid",
            "123",
            true,
            false,
            false,
            true,
            "Visa",
            TestName = "Validate_ExpiryParseFails_UsesOriginalExpiry")]
        public void Validate_ShouldMapResultsCorrectly(
            string number,
            string expiry,
            string cvc,
            bool isNumberValid,
            bool canParseExpiry,
            bool isExpiryValid,
            bool isCvcValid,
            string expectedBrand)
        {
            // Arrange
            var req = new CardRequest
            {
                Number = number,
                Expiry = expiry,
                Cvc = cvc
            };

            // Act
            var result = _cardService.Validate(req);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.IsValidNumber, Is.EqualTo(isNumberValid));
                Assert.That(result.IsValidExpiry, Is.EqualTo(canParseExpiry && isExpiryValid));
                Assert.That(result.IsValidCvc, Is.EqualTo(isCvcValid));
                Assert.That(result.Brand, Is.EqualTo(expectedBrand));
            });
        }
    }
}