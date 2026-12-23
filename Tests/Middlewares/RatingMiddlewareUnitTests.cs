using Entities;
using Microsoft.AspNetCore.Http;
using Moq;
using Services;
using WebApi.Middlewares;

namespace Tests.Middlewares
{
    [Trait("Category", "Unit")]
    public class RatingMiddlewareUnitTests
    {
        private readonly Mock<IRatingService> _serviceMock = new();
        private readonly DefaultHttpContext _httpContext = new();
        private readonly RatingMiddleware _middleware;
        private HttpContext? _contextPassedToNext;
        private Rating? _savedRating;

        public RatingMiddlewareUnitTests()
        {
            _httpContext.Request.Host = new HostString("localhost", 5222);
            _httpContext.Request.Method = HttpMethods.Post;
            _httpContext.Request.Path = "/users";
            _middleware = new RatingMiddleware(context =>
            {
                _contextPassedToNext = context;
                return Task.CompletedTask;
            });
            SetupRowsAffected(1);
        }

        [Fact]
        public async Task Invoke_AnyRequest_SavesRequestDetails()
        {
            _httpContext.Request.Headers.Referer = "http://localhost:5222/Home.html";
            _httpContext.Request.Headers.UserAgent = "TestAgent";

            await _middleware.Invoke(_httpContext, _serviceMock.Object);

            Assert.NotNull(_savedRating);
            Assert.Equal("localhost:5222", _savedRating.Host);
            Assert.Equal("POST", _savedRating.Method);
            Assert.Equal("/users", _savedRating.Path);
            Assert.Equal("http://localhost:5222/Home.html", _savedRating.Referer);
            Assert.Equal("TestAgent", _savedRating.UserAgent);
        }

        [Fact]
        public async Task Invoke_AnyRequest_SavesCurrentDate()
        {
            var before = DateTime.Now;

            await _middleware.Invoke(_httpContext, _serviceMock.Object);

            Assert.NotNull(_savedRating?.RecordDate);
            Assert.InRange(_savedRating.RecordDate.Value, before, DateTime.Now);
        }

        [Fact]
        public async Task Invoke_MissingHeaders_SavesNullRefererAndUserAgent()
        {
            await _middleware.Invoke(_httpContext, _serviceMock.Object);

            Assert.NotNull(_savedRating);
            Assert.Null(_savedRating.Referer);
            Assert.Null(_savedRating.UserAgent);
        }

        [Fact]
        public async Task Invoke_RatingSaved_CallsNextWithSameContext()
        {
            await _middleware.Invoke(_httpContext, _serviceMock.Object);

            Assert.Same(_httpContext, _contextPassedToNext);
        }

        [Fact]
        public async Task Invoke_NoRowsAffected_ThrowsAndDoesNotCallNext()
        {
            SetupRowsAffected(0);

            await Assert.ThrowsAsync<Exception>(() => _middleware.Invoke(_httpContext, _serviceMock.Object));

            Assert.Null(_contextPassedToNext);
        }

        private void SetupRowsAffected(int rowsAffected)
        {
            _serviceMock
                .Setup(s => s.AddRating(It.IsAny<Rating>()))
                .Callback((Rating rating) => _savedRating = rating)
                .Returns(rowsAffected);
        }
    }
}
