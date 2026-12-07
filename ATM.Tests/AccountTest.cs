using Xunit;

namespace ATM.Tests
{
    public class AccountTest
    {
        [Theory]
        [InlineData(5000, 5000, true)]
        [InlineData(7000, 5000, false)]
        public void GetBalanceTest(int initialBalance, int expectedBalance, bool isEqual)
        {
            Account account = new(initialBalance);

            Assert.Equal(expectedBalance == account.GetBalance(), isEqual);
        }

        [Theory]
        [InlineData(5000, 4000, true)]
        [InlineData(5000, 7000, false)]
        [InlineData(5000, -1000, false)]
        public void WithDrawTest(int initialBalance, int withdrawAmount, bool result)
        {
            Account account = new(initialBalance);

            Assert.Equal(result, account.Withdraw(withdrawAmount));
            Assert.True(account.GetBalance() >= 0);
        }

        [Theory]
        [InlineData(1000, true)]
        [InlineData(-1000, false)]
        public void DepositTest(int depositAmount, bool result)
        {
            Account account = new(5000);

            Assert.Equal(result, account.Deposit(depositAmount));
        }
    }
}