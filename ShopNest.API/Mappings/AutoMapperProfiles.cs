using AutoMapper;
using ShopNest.API.Models.Domain;
using ShopNest.API.Models.DTO;

namespace ShopNest.API.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Category, CategoryDto>();
            CreateMap<ProductImage, ProductImageDto>();
            CreateMap<Product, ProductDto>();
            CreateMap<AddProductRequestDto, Product>()
    .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ?? true))
    .ForMember(dest => dest.Images, opt => opt.MapFrom(src =>
        (src.ImageUrls ?? new List<string>())
            .Select((url, index) => new ProductImage { Url = url, IsPrimary = index == 0 })));

            CreateMap<UpdateProductRequestDto, Product>()
                .IncludeBase<AddProductRequestDto, Product>();
        }
    }
}