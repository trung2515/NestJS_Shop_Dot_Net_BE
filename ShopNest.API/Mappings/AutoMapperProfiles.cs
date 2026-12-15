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
        }
    }
}