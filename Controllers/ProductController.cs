namespace CommerceShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(
            IProductService productService)
        {
            _productService = productService;
        }
        // https://localhost:7227/api/Product
        // Get All Product for admin page
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetAllAsync([FromQuery] PaginationQuery page)
            => Ok(await _productService.GetProductAll(page));

        [HttpGet("GetActive")]
        [AllowAnonymous]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetActiveAllAsync([FromQuery] PaginationQuery page)
            => Ok(await _productService.GetActiveProductAll(page));

        [HttpGet("{slug}")]
        [Authorize(Roles = "Administrator")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetProdcutByIdAsync(string slug)
        {
            return Ok(await _productService.GetProdcutforUserBySlug(slug));
        }
        [HttpGet("Active")]
        [AllowAnonymous]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetProdcutforUserBySlugAsync(string slug)
        {
            return Ok(await _productService.GetProdcutforUserBySlug(slug));
        }
        // add new product whith files
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> NewProductAsync(Add_UpdateProductDto dto)
        {
            await _productService.AddProductAsync(dto);
            return Ok("Product Added Successfully");
        }
        [HttpPut]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> UpdateProductAsync(int Id, Add_UpdateProductDto dto)
        {
            await _productService.UpdateProductAsync(Id, dto);
            return Ok("product updated successfully");
        }
        [HttpPut("State")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> StateProductAsync(int Id, bool Active)
        {
            await _productService.StateProduct(Id, Active);
            return Ok("State Product Updated successfully");
        }
        // add - remove - update mainfile to product
        [HttpPut("UpdateProductMedia")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> UpdateProductMediaAsync([FromForm] UpdateProductMediaDto dto)
        {
            await _productService.UpdateProductMediaAsync(dto);
            return Ok("Product Media Is Updated");
        }
        [HttpDelete]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteProductAsync(int Id, CancellationToken cancellationToken = default)
        {
            await _productService.Delete(Id, cancellationToken);
            return Ok();
        }
    }
}