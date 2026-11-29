using AutoMapper;
using Entities;
using DTOs;
namespace WebApi
{
    public class AutoMapping:Profile
    {
        public AutoMapping()
        {
            CreateMap<Category, CategoryDTO>()
                .ForCtorParam("Products", opt => opt.MapFrom(src => src.ProductsDbs.Select(p => p.ProductName)));
            CreateMap<ProductsDb, ProductDTO>()
                 .ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName));
            CreateMap<User, UserDTOResponse>();
            CreateMap<UserDTORequest,User>();
            CreateMap<LogInUserDTO, LogInUser>();
            CreateMap<Order, OrderDTOResponse>()
                .ForCtorParam("OrderItems", opt => opt.MapFrom(src => src.OrderItems.Select(o => o.Product.ProductName)));

        }
    }
}
