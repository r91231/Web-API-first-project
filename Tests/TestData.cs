using AutoMapper;
using Entities;
using Microsoft.Extensions.Logging;
using Moq;
using WebApi;
using Zxcvbn;

namespace Tests
{
    /// <summary>
    /// Builders for entities and helpers shared by the test classes.
    /// </summary>
    internal static class TestData
    {
        public const string DefaultEmail = "user@test.com";
        public const string DefaultPassword = "Pass1234!";

        public static Category CreateCategory(int id = 0, string name = "Fruit")
        {
            return new Category { Id = id, CategoryName = name };
        }

        public static ProductsDb CreateProduct(
            int id = 0,
            string name = "Apple",
            decimal price = 5,
            string? description = "Red fruit",
            Category? category = null)
        {
            category ??= CreateCategory();
            var product = new ProductsDb
            {
                Id = id,
                ProductName = name,
                Price = price,
                Description = description,
                ImageName = "image.png",
                Category = category,
                CategoryId = category.Id
            };
            category.ProductsDbs.Add(product);
            return product;
        }

        public static Order CreateOrder(int id = 0, int userId = 1, params OrderItem[] items)
        {
            return new Order
            {
                Id = id,
                UserId = userId,
                Date = new DateTime(2026, 1, 1),
                TotalSum = 100,
                OrderItems = items.ToList()
            };
        }

        /// <summary>Order item that references the product by id only (for saving to a real database).</summary>
        public static OrderItem CreateOrderItem(int productId, int quantity = 1)
        {
            return new OrderItem { ProductId = productId, Quentity = quantity };
        }

        /// <summary>Order item with its product navigation loaded (for in-memory tests and mapping).</summary>
        public static OrderItem CreateOrderItem(ProductsDb product, int quantity = 1)
        {
            return new OrderItem { ProductId = product.Id, Product = product, Quentity = quantity };
        }

        public static User CreateUser(
            int id = 0,
            string email = DefaultEmail,
            string password = DefaultPassword,
            string firstName = "Test",
            string lastName = "User")
        {
            return new User
            {
                Id = id,
                Email = email,
                Password = password,
                FirstName = firstName,
                LastName = lastName
            };
        }

        public static Rating CreateRating(string? referer = "http://localhost/Home.html", string? userAgent = "TestAgent")
        {
            return new Rating
            {
                Host = "localhost",
                Method = "GET",
                Path = "/users",
                Referer = referer,
                UserAgent = userAgent,
                RecordDate = new DateTime(2026, 1, 1)
            };
        }

        /// <summary>
        /// zxcvbn's <see cref="Result.Score"/> has a non-public setter, so it is set through reflection.
        /// </summary>
        public static Result CreatePasswordResult(int score)
        {
            var result = new Result();
            typeof(Result).GetProperty(nameof(Result.Score))!
                .GetSetMethod(nonPublic: true)!
                .Invoke(result, [score]);
            return result;
        }

        public static IMapper CreateMapper()
        {
            var configuration = new MapperConfiguration(config => config.AddProfile<AutoMapping>());
            return configuration.CreateMapper();
        }

        /// <summary>Verifies how many errors containing <paramref name="messagePart"/> were logged.</summary>
        public static void VerifyErrorsLogged<T>(this Mock<ILogger<T>> loggerMock, Times times, string messagePart = "")
        {
            loggerMock.Verify(
                l => l.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((state, _) => state!.ToString()!.Contains(messagePart)),
                    It.IsAny<Exception?>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                times);
        }
    }
}
