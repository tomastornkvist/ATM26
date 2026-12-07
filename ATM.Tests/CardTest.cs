using Xunit;

namespace ATM.Tests
{
    public class CardTest
    {
        [Theory]
        [InlineData("1234", true)]
        [InlineData("4321", false)]
        [InlineData(null, false)]
        [InlineData("", false)]
        public void MatchesPinTest(string pinCode, bool result)
        {
            Account account = new(5000);
            Card card = new("1234567890", "1234", account);

            Assert.Equal(result, card.MatchesPin(pinCode));
        }
    }
}