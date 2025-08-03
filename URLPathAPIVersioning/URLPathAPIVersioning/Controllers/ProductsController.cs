using Microsoft.AspNetCore.Mvc;
using URLPathAPIVersioning.Models;

namespace URLPathAPIVersioning.Controllers
{
    [ApiController]
    // Defines the route template with version parameter for the entire controller.
    [Route("api/v{version:apiVersion}/products")]
    public class ProductsController : ControllerBase
    {
        // Action method to get a list of products for version 1.0
        [HttpGet]
        // Specifies that this action only supports API version 1.0.
        [ApiVersion("1.0")]
        public IEnumerable<Product> GetProductsV1()
        {
            // Returns a hardcoded list of products specifically for version 1.0 of the API.
            return new List<Product>
            {
                new Product { Id = 1, Name = "Apple", Price = 1.50, Category = "Fruit" },
                new Product { Id = 2, Name = "Bread", Price = 2.25, Category = "Bakery" }
            };
        }
        // Action method to get a single product by ID for version 1.0
        [HttpGet]
        // Specifies the route for this action, appending the Id parameter to the base route.
        [Route("{Id}")]
        // Specifies that this action only supports API version 1.0.
        [ApiVersion("1.0")]
        public Product GetProductsByIdV1(int Id)
        {
            // Returns a hardcoded product matching the provided ID.
            return new Product { Id = Id, Name = "Apple", Price = 1.50, Category = "Fruit" }; // Returns a Product object.
        }
        // Action method to get a list of products for version 2.0
        [HttpGet]
        // Specifies that this action supports API version 2.0.
        [ApiVersion("2.0")]
        public IEnumerable<Product> GetProductsV2()
        {
            // Returns a hardcoded list of products specifically for version 2.0 of the API, with an additional product.
            return new List<Product>
            {
                new Product { Id = 1, Name = "Apple", Price = 1.50, Category = "Fruit" },
                new Product { Id = 2, Name = "Bread", Price = 2.25, Category = "Bakery" },
                new Product { Id = 3, Name = "Carrot", Price = 0.75, Category = "Vegetable" }
            };
        }
    }
}
