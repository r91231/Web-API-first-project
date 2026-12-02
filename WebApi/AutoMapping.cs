using AutoMapper;
using Entities;
using DTOs;
namespace WebApi
{
    public class AutoMapping:Profile
    {
        public AutoMapping()
        {
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<ProductsDb, ProductDTO>().ForCtorParam("CategoryName",opt=> opt.MapFrom(src=>src.Category.CategoryName)).ReverseMap();
            CreateMap<User, UserDTOResponse>().ReverseMap();
            CreateMap<UserDTORequest, User>().ReverseMap();
            CreateMap<LogInUserDTO, LogInUser>().ReverseMap();
            CreateMap<Order, OrderDTOResponse>().ReverseMap();
            CreateMap<Order, OrderDTORequest>().ReverseMap();
            CreateMap<OrderItem, OrderItemDTOResponse>().ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName)).ReverseMap();
            CreateMap<OrderItem, OrderItemDTORequest>().ReverseMap();

        }
    }
}
