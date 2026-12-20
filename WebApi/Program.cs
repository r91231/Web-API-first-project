using Microsoft.EntityFrameworkCore;
using Repositories;
using Services;
using NLog.Web;
using WebApi.Middlewares;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IUserService, UsersService>();
builder.Services.AddTransient<IStrongPasswordService, StrongPasswordService>();
builder.Services.AddTransient<IProductService, ProductService>();
builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<IOrderRepository, OrderRepository>();
builder.Services.AddTransient<IOrderService, OrderService>();
builder.Services.AddTransient<ICategoryRepository, CategoryRepository>();
builder.Services.AddTransient<ICategoryService, CategoryService>();
builder.Services.AddTransient<IRatingRepository, RatingRepository>();
builder.Services.AddTransient<IRatingService, RatingService>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddDbContext<StoreDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Home")), ServiceLifetime.Transient);
builder.Services.AddOpenApi();
builder.Host.UseNLog();


var app = builder.Build();


// Configure the HTTP request pipeline.
app.UseErrorHandlingMiddleware();
app.Map("/api", app2 =>
{
    app2.UseRouting();
    app2.UseRatingMiddleware();
    app2.UseEndpoints(endpoint =>
    {
        endpoint.MapControllers();
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseStaticFiles();


app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();
app.Run();
