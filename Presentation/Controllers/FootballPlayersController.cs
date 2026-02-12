namespace MatchDayHub.Presentation.Controllers;

using Microsoft.AspNetCore.Mvc;
using MatchDayHub.Application.UseCases;
using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Mappers;
using MatchDayHub.Application.Validators;
using Microsoft.Extensions.Logging;

/// <summary>
/// Controlador para gestionar jugadores de fútbol
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class FootballPlayersController : ControllerBase
{
    private readonly GetFootballPlayerByIdUseCase _getByIdUseCase;
    private readonly GetAllFootballPlayersUseCase _getAllUseCase;
    private readonly CreateFootballPlayerUseCase _createUseCase;
    private readonly UpdateFootballPlayerUseCase _updateUseCase;
    private readonly DeleteFootballPlayerUseCase _deleteUseCase;
    private readonly ILogger<FootballPlayersController> _logger;

    public FootballPlayersController(
        GetFootballPlayerByIdUseCase getByIdUseCase,
        GetAllFootballPlayersUseCase getAllUseCase,
        CreateFootballPlayerUseCase createUseCase,
        UpdateFootballPlayerUseCase updateUseCase,
        DeleteFootballPlayerUseCase deleteUseCase,
        ILogger<FootballPlayersController> logger)
    {
        _getByIdUseCase = getByIdUseCase;
        _getAllUseCase = getAllUseCase;
        _createUseCase = createUseCase;
        _updateUseCase = updateUseCase;
        _deleteUseCase = deleteUseCase;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene un jugador por su ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(FootballPlayerResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FootballPlayerResponseDto>> GetById(int id)
    {
        if (id <= 0)
            return BadRequest("El ID debe ser un número positivo");

        _logger.LogInformation("Obteniendo jugador con ID: {PlayerId}", id);
        
        var player = await _getByIdUseCase.ExecuteAsync(id);
        if (player == null)
        {
            _logger.LogWarning("Jugador no encontrado con ID: {PlayerId}", id);
            return NotFound();
        }
        
        return Ok(FootballPlayerMapper.ToResponseDto(player));
    }

    /// <summary>
    /// Obtiene todos los jugadores
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FootballPlayerResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<FootballPlayerResponseDto>>> GetAll()
    {
        _logger.LogInformation("Obteniendo todos los jugadores");
        
        var players = await _getAllUseCase.ExecuteAsync();
        return Ok(players.Select(FootballPlayerMapper.ToResponseDto));
    }

    /// <summary>
    /// Crea un nuevo jugador
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(FootballPlayerResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FootballPlayerResponseDto>> Create(CreateFootballPlayerDto dto)
    {
        if (dto == null)
            return BadRequest("Los datos del jugador son requeridos");

        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);
        if (!isValid)
        {
            _logger.LogWarning("Validación fallida al crear jugador: {Error}", error);
            return BadRequest(error);
        }

        _logger.LogInformation("Creando nuevo jugador: {PlayerName}", dto.Name);
        
        var player = FootballPlayerMapper.ToDomainEntity(dto);
        var id = await _createUseCase.ExecuteAsync(player);
        player.Id = id;
        
        _logger.LogInformation("Jugador creado exitosamente con ID: {PlayerId}", id);
        return CreatedAtAction(nameof(GetById), new { id }, FootballPlayerMapper.ToResponseDto(player));
    }

    /// <summary>
    /// Actualiza un jugador existente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, CreateFootballPlayerDto dto)
    {
        if (id <= 0)
            return BadRequest("El ID debe ser un número positivo");

        if (dto == null)
            return BadRequest("Los datos del jugador son requeridos");

        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);
        if (!isValid)
        {
            _logger.LogWarning("Validación fallida al actualizar jugador {PlayerId}: {Error}", id, error);
            return BadRequest(error);
        }

        var existingPlayer = await _getByIdUseCase.ExecuteAsync(id);
        if (existingPlayer == null)
        {
            _logger.LogWarning("Intento de actualizar jugador no encontrado: {PlayerId}", id);
            return NotFound();
        }

        _logger.LogInformation("Actualizando jugador con ID: {PlayerId}", id);
        
        var player = FootballPlayerMapper.ToDomainEntity(dto);
        player.Id = id;
        await _updateUseCase.ExecuteAsync(player);
        
        _logger.LogInformation("Jugador actualizado exitosamente: {PlayerId}", id);
        return NoContent();
    }

    /// <summary>
    /// Elimina un jugador
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return BadRequest("El ID debe ser un número positivo");

        _logger.LogInformation("Eliminando jugador con ID: {PlayerId}", id);
        
        var existingPlayer = await _getByIdUseCase.ExecuteAsync(id);
        if (existingPlayer == null)
        {
            _logger.LogWarning("Intento de eliminar jugador no encontrado: {PlayerId}", id);
            return NotFound();
        }

        await _deleteUseCase.ExecuteAsync(id);
        
        _logger.LogInformation("Jugador eliminado exitosamente: {PlayerId}", id);
        return NoContent();
    }
}
