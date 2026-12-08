using AutoMapper;
using Entities;
using DTOs;

namespace WebAPI
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<OrderItem, OrderItemResponseDTO>()
                .ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName));
            CreateMap<OrderItemRequestDTO, OrderItem>();
            CreateMap<Order, OrderResponseDTO>();
            CreateMap<OrderRequestDTO, Order>();
            CreateMap<Product, ProductDTO>()
                .ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName))
                .ReverseMap();
            CreateMap<User, UserResponseDTO>();
            CreateMap<UserRequestDTO ,User>();
            CreateMap<Userlog, UserLoginDTO>().ReverseMap();
        }
    }
}
