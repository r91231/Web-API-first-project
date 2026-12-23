using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using WebApi.Middlewares;

namespace Tests.Middlewares
{
    [Trait("Category", "Unit")]
    public class ErrorHandlingMiddlewareUnitTests
    {
        private const string ErrorMessage = "Something failed";

        private readonly Mock<ILogger<ErrorHandlingMiddleware>> _loggerMock = new();
        private readonly DefaultHttpContext _httpContext = new();

        [Fact]
        public async Task Invoke_NextSucceeds_KeepsStatusCodeAndDoesNotLogError()
        {
            var middleware = new ErrorHandlingMiddleware(context =>
            {
                context.Response.StatusCode = StatusCodes.Status201Created;
                return Task.CompletedTask;
            });

            await middleware.Invoke(_httpContext, _loggerMock.Object);

            Assert.Equal(StatusCodes.Status201Created, _httpContext.Response.StatusCode);
            _loggerMock.VerifyErrorsLogged(Times.Never());
        }

        [Fact]
        public async Task Invoke_NextThrows_SetsInternalServerErrorWithoutRethrowing()
        {
            await CreateThrowingMiddleware().Invoke(_httpContext, _loggerMock.Object);

            Assert.Equal(StatusCodes.Status500InternalServerError, _httpContext.Response.StatusCode);
        }

        [Fact]
        public async Task Invoke_NextThrows_LogsExceptionMessage()
        {
            await CreateThrowingMiddleware().Invoke(_httpContext, _loggerMock.Object);

            _loggerMock.VerifyErrorsLogged(Times.Once(), ErrorMessage);
        }

        private static ErrorHandlingMiddleware CreateThrowingMiddleware()
        {
            return new ErrorHandlingMiddleware(_ => throw new InvalidOperationException(ErrorMessage));
        }
    }
}
