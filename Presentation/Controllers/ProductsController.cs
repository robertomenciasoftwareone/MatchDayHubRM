namespace MatchDayHub.Presentation.Controllers;

using Microsoft.AspNetCore.Mvc;
using MatchDayHub.Application.UseCases;
using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Mappers;
using MatchDayHub.Application.Validators;

/// <summary>
/// Controlador para gestionar productos de tienda
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly GetProductByIdUseCase _getByIdUseCase;
    private readonly GetAllProductsUseCase _getAllUseCase;
    private readonly GetProductsByPlayerIdUseCase _getByPlayerIdUseCase;
    private readonly CreateProductUseCase _createUseCase;
    private readonly UpdateProductUseCase _updateUseCase;
    private readonly DeleteProductUseCase _deleteUseCase;
    private readonly GetFootballPlayerByIdUseCase _getPlayerUseCase;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        GetProductByIdUseCase getByIdUseCase,
        GetAllProductsUseCase getAllUseCase,
        GetProductsByPlayerIdUseCase getByPlayerIdUseCase,
        CreateProductUseCase createUseCase,
        UpdateProductUseCase updateUseCase,
        DeleteProductUseCase deleteUseCase,
        GetFootballPlayerByIdUseCase getPlayerUseCase,
        ILogger<ProductsController> logger)
    {
        _getByIdUseCase = getByIdUseCase;
        _getAllUseCase = getAllUseCase;
        _getByPlayerIdUseCase = getByPlayerIdUseCase;
        _createUseCase = createUseCase;
        _updateUseCase = updateUseCase;
        _deleteUseCase = deleteUseCase;
        _getPlayerUseCase = getPlayerUseCase;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene un producto por su ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductResponseDto>> GetById(int id)
    {
        if (id <= 0)
            return BadRequest("El ID debe ser un número positivo");

        _logger.LogInformation("Obteniendo producto con ID: {ProductId}", id);
        
        var product = await _getByIdUseCase.ExecuteAsync(id);
        if (product == null)
        {
            _logger.LogWarning("Producto no encontrado con ID: {ProductId}", id);
            return NotFound();
        }
        
        return Ok(ProductMapper.ToResponseDto(product));
    }

    /// <summary>
    /// Obtiene todos los productos
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAll()
    {
        _logger.LogInformation("Obteniendo todos los productos");
        
        var products = await _getAllUseCase.ExecuteAsync();
        return Ok(products.Select(ProductMapper.ToResponseDto));
    }

    /// <summary>
    /// Obtiene productos de un jugador específico
    /// </summary>
    [HttpGet("player/{playerId}")]
    [ProducesResponseType(typeof(IEnumerable<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetByPlayerId(int playerId)
    {
        if (playerId <= 0)
            return BadRequest("El ID del jugador debe ser un número positivo");

        _logger.LogInformation("Obteniendo productos para jugador: {PlayerId}", playerId);
        
        var products = await _getByPlayerIdUseCase.ExecuteAsync(playerId);
        return Ok(products.Select(ProductMapper.ToResponseDto));
    }

    /// <summary>
    /// Crea un nuevo producto
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductResponseDto>> Create(CreateProductDto dto)
    {
        if (dto == null)
            return BadRequest("Los datos del producto son requeridos");

        var (isValid, error) = ProductValidator.ValidateCreateProduct(dto);
        if (!isValid)
        {
            _logger.LogWarning("Validación fallida al crear producto: {Error}", error);
            return BadRequest(error);
        }

        // Validar que el jugador existe
        var player = await _getPlayerUseCase.ExecuteAsync(dto.FootballPlayerId);
        if (player == null)
        {
            _logger.LogWarning("Intento de crear producto con jugador inexistente: {PlayerId}", dto.FootballPlayerId);
            return BadRequest("El jugador especificado no existe");
        }

        _logger.LogInformation("Creando nuevo producto: {ProductName}", dto.Name);
        
        var product = ProductMapper.ToDomainEntity(dto);
        var id = await _createUseCase.ExecuteAsync(product);
        product.Id = id;
        
        _logger.LogInformation("Producto creado exitosamente con ID: {ProductId}", id);
        return CreatedAtAction(nameof(GetById), new { id }, ProductMapper.ToResponseDto(product));
    }

    /// <summary>
    /// Actualiza un producto existente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, CreateProductDto dto)
    {
        if (id <= 0)
            return BadRequest("El ID debe ser un número positivo");

        if (dto == null)
            return BadRequest("Los datos del producto son requeridos");

        var (isValid, error) = ProductValidator.ValidateCreateProduct(dto);
        if (!isValid)
        {
            _logger.LogWarning("Validación fallida al actualizar producto {ProductId}: {Error}", id, error);
            return BadRequest(error);
        }

        var existingProduct = await _getByIdUseCase.ExecuteAsync(id);
        if (existingProduct == null)
        {
            _logger.LogWarning("Intento de actualizar producto no encontrado: {ProductId}", id);
            return NotFound();
        }

        // Validar que el jugador existe
        var player = await _getPlayerUseCase.ExecuteAsync(dto.FootballPlayerId);
        if (player == null)
        {
            _logger.LogWarning("Intento de actualizar producto con jugador inexistente: {PlayerId}", dto.FootballPlayerId);
            return BadRequest("El jugador especificado no existe");
        }

        _logger.LogInformation("Actualizando producto con ID: {ProductId}", id);
        
        var product = ProductMapper.ToDomainEntity(dto);
        product.Id = id;
        await _updateUseCase.ExecuteAsync(product);
        
        _logger.LogInformation("Producto actualizado exitosamente: {ProductId}", id);
        return NoContent();
    }

    /// <summary>
    /// Elimina un producto
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return BadRequest("El ID debe ser un número positivo");

        _logger.LogInformation("Eliminando producto con ID: {ProductId}", id);
        
        var existingProduct = await _getByIdUseCase.ExecuteAsync(id);
        if (existingProduct == null)
        {
            _logger.LogWarning("Intento de eliminar producto no encontrado: {ProductId}", id);
            return NotFound();
        }

        await _deleteUseCase.ExecuteAsync(id);
        
        _logger.LogInformation("Producto eliminado exitosamente: {ProductId}", id);
        return NoContent();
    }
}
