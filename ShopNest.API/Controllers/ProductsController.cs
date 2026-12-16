using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ShopNest.API.CustomActionFilters;
using ShopNest.API.Models.Domain;
using ShopNest.API.Models.DTO;
using ShopNest.API.Repositories;

namespace ShopNest.API.Controllers
{
    [Route("products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository productRepository;
        private readonly IMapper mapper;

        public ProductsController(IProductRepository productRepository, IMapper mapper)
        {
            this.productRepository = productRepository;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? q, [FromQuery] Guid? categoryId,
        [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] string? sort)
        {
            var products = await productRepository.GetAllAsync(q, categoryId, minPrice, maxPrice, sort);
            return Ok(mapper.Map<List<ProductDto>>(products));
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var product = await productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<ProductDto>(product));
        }
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] AddProductRequestDto request)
        {
            var product = mapper.Map<Product>(request);
            product = await productRepository.CreateAsync(product);
            var dto = mapper.Map<ProductDto>(product);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);   // 201
        }

        [HttpPatch("{id:guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateProductRequestDto request)
        {
            var product = await productRepository.UpdateAsync(id, mapper.Map<Product>(request));
            return Ok(mapper.Map<ProductDto>(product));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var product = await productRepository.SoftDeleteAsync(id);
            return Ok(mapper.Map<ProductDto>(product));
        }
    }
}
