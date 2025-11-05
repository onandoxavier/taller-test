using Microsoft.AspNetCore.Mvc;
using taller_test.Model.Commands;
using taller_test.Model.Entities;
using taller_test.Model.Interfaces;

namespace taller_test.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    public readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Get all products
    /// </summary>
    /// <returns></returns>
    [HttpGet(Name = "GetProducts")]
    public async Task<ActionResult<List<Product>>> GetAll()
    {
        var result = await _productService.GetAll();
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a product by its unique identifier.
    /// </summary>
    /// <remarks>This method returns an HTTP 200 response with the product data if the product is found, or an
    /// HTTP 404 response if the product does not exist.</remarks>
    /// <param name="id">The unique identifier of the product to retrieve. Must be a valid product ID.</param>
    /// <returns>An <see cref="ActionResult{Product}"/> containing the requested product if found; otherwise, a <see
    /// cref="NotFoundResult"/> if no product with the specified ID exists.</returns>
    [HttpGet("{id}", Name = "GetProductById")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _productService.GetById(id);
        if (product == null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    /// <summary>
    /// Creates a new product using the specified command data.
    /// </summary>
    /// <remarks>The created product can be retrieved using the route named "GetProducts" with the returned
    /// product identifier. This action requires a valid product creation command in the request body.</remarks>
    /// <param name="command">The command containing the details of the product to create. Must not be null and must satisfy all validation
    /// requirements.</param>
    /// <returns>An <see cref="IActionResult"/> that represents the result of the creation operation. Returns a 201 Created
    /// response with the created product if successful; otherwise, returns a 400 Bad Request response if the input is
    /// invalid.</returns>
    [HttpPost(Name = "CreateProduct")]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);            

        var result = await _productService.CreateProduct(command);

        return CreatedAtRoute("GetProducts", new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates the details of an existing product with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the product to update. Must match the <paramref name="Id"/> property of <paramref
    /// name="command"/>.</param>
    /// <param name="command">An object containing the updated product information. The <paramref name="Id"/> property must correspond to the
    /// product being updated.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the update operation. Returns <see
    /// cref="BadRequestResult"/> if the identifiers do not match, <see cref="NotFoundResult"/> if the product does not
    /// exist, or <see cref="NoContentResult"/> if the update is successful.</returns>
    [HttpPut("{id}", Name = "UpdateProduct")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductCommand command)
    {
        if (id != command.Id)
            return BadRequest();        
        
        var result = await _productService.UpdateProduct(command);

        if (result == null)
            return NotFound();
        
        return NoContent();
    }

    /// <summary>
    /// Deletes the product with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the product to delete. Must be a valid product ID.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the delete operation. Returns <see
    /// cref="NotFoundResult"/> if the product does not exist; otherwise, returns <see cref="NoContentResult"/> if the
    /// deletion is successful.</returns>
    [HttpDelete("{id}", Name = "DeleteProduct")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productService.DeleteById(id);

        if(!result)
            return NotFound();
        
        return NoContent();
    }
}
