using System;
using System.Web.Http;
using Tyrion.Products.Business.Interfaces;
using Tyrion.WebApi.Models;

namespace Tyrion.WebApi.Controllers
{
    [RoutePrefix("api/products")]
    public class ProductsController : ApiController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET api/products
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var products = _productService.GetAll();
                return Ok(ApiResponse<object>.SuccessResponse(products));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/products/{id}
        [HttpGet]
        [Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id)
        {
            try
            {
                var product = _productService.GetById(id);
                if (product == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(product));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/products/sku/{sku}
        [HttpGet]
        [Route("sku/{sku}")]
        public IHttpActionResult GetBySku(string sku)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sku))
                    return BadRequest("SKU is required.");

                var product = _productService.GetBySku(sku);
                if (product == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(product));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/products/category/{category}
        [HttpGet]
        [Route("category/{category}")]
        public IHttpActionResult GetByCategory(string category)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(category))
                    return BadRequest("Category is required.");

                var products = _productService.GetByCategory(category);
                return Ok(ApiResponse<object>.SuccessResponse(products));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/products/search?query={query}
        [HttpGet]
        [Route("search")]
        public IHttpActionResult Search([FromUri] string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return BadRequest("Search query is required.");

                var results = _productService.Search(query);
                return Ok(ApiResponse<object>.SuccessResponse(results));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/products
        [HttpPost]
        [Route("")]
        public IHttpActionResult Create([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var product = _productService.Create(request);
                return Ok(ApiResponse<object>.SuccessResponse(product, "Product created successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT api/products/{id}
        [HttpPut]
        [Route("{id:guid}")]
        public IHttpActionResult Update(Guid id, [FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var product = _productService.Update(id, request);
                if (product == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(product, "Product updated successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE api/products/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        public IHttpActionResult Deactivate(Guid id)
        {
            try
            {
                var result = _productService.Deactivate(id);
                if (!result)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse((object)null, "Product deactivated successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
