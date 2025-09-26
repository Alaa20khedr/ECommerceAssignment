using AutoMapper;
using ECommerce.Data.DTOs;
using ECommerce.Data.Entities;
namespace ECommerce.API.Mapping
{
 
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
           

            CreateMap<User, UserDto>()
        .ForMember(dest => dest.LastLoginTime, opt => opt.MapFrom(src => src.LastLoginTime));

          
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => BCrypt.Net.BCrypt.HashPassword(src.Password)))
                .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
                .ForMember(dest => dest.Products, opt => opt.Ignore())
                .ForMember(dest => dest.LastLoginTime, opt => opt.MapFrom(src => DateTime.UtcNow));

            // Product mappings
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CreatedByUserName, opt => opt.MapFrom(src => src.CreatedByUser.UserName))
                .ReverseMap()
                .ForMember(dest => dest.CreatedByUser, opt => opt.Ignore());

            CreateMap<CreateProductDto, Product>()
                .ForMember(dest => dest.ImagePath, opt => opt.Ignore()) 
                .ForMember(dest => dest.CreatedByUser, opt => opt.Ignore());

            CreateMap<UpdateProductDto, Product>()
                .ForMember(dest => dest.ImagePath, opt => opt.Ignore()) 
                .ForMember(dest => dest.ProductCode, opt => opt.Ignore()) 
                .ForMember(dest => dest.CreatedByUserId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedByUser, opt => opt.Ignore());

            // Auth mappings
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.Password, opt => opt.Ignore()) 
                .ForMember(dest => dest.Products, opt => opt.Ignore());
        }
    }
}
