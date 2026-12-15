using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ShopNest.API.Models.DTO;
using ShopNest.API.Repositories;

namespace ShopNest.API.Controllers
{
    [Route("categories")]   
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly IMapper mapper;

        public CategoriesController(ICategoryRepository categoryRepository, IMapper mapper)
        {
            this.categoryRepository = categoryRepository;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await categoryRepository.GetAllAsync();
            return Ok(mapper.Map<List<CategoryDto>>(categories));
        }
    }
}