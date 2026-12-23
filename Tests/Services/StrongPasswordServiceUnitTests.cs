using Services;

namespace Tests.Services
{
    [Trait("Category", "Unit")]
    public class StrongPasswordServiceUnitTests
    {
        private readonly StrongPasswordService _service = new();

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void GetStrongPassword_EmptyOrNullPassword_ReturnsScoreZero(string? password)
        {
            var result = _service.GetStrongPassword(password!);

            Assert.Equal(0, result.Score);
        }

        [Theory]
        [InlineData("password")]
        [InlineData("123456")]
        [InlineData("qwerty")]
        public void GetStrongPassword_CommonPassword_ReturnsScoreZero(string password)
        {
            var result = _service.GetStrongPassword(password);

            Assert.Equal(0, result.Score);
        }

        [Fact]
        public void GetStrongPassword_LongRandomPassword_ReturnsScoreFour()
        {
            var result = _service.GetStrongPassword("v7#Qm!2xLp$9Rz@Wk4");

            Assert.Equal(4, result.Score);
        }

        [Fact]
        public void GetStrongPassword_AnyPassword_ReturnsResultForThatPassword()
        {
            var result = _service.GetStrongPassword(TestData.DefaultPassword);

            Assert.Equal(TestData.DefaultPassword, result.Password);
        }
    }
}
