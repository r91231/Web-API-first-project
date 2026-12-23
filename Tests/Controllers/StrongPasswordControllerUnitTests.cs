using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace Tests.Controllers
{
    [Trait("Category", "Unit")]
    public class StrongPasswordControllerUnitTests
    {
        private readonly Mock<IStrongPasswordService> _serviceMock = new();
        private readonly StrongPasswordController _controller;

        public StrongPasswordControllerUnitTests()
        {
            _controller = new StrongPasswordController(_serviceMock.Object);
        }

        [Theory]
        [InlineData(TestData.DefaultPassword)]
        [InlineData("")]
        public void Post_AnyPassword_ReturnsOkWithServiceResult(string password)
        {
            var expected = TestData.CreatePasswordResult(3);
            _serviceMock.Setup(s => s.GetStrongPassword(password)).Returns(expected);

            var result = _controller.Post(password);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Same(expected, ok.Value);
        }
    }
}
