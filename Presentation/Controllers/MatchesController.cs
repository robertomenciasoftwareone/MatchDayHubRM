namespace MatchDayHub.Presentation.Controllers;

using Microsoft.AspNetCore.Mvc;
using MatchDayHub.Application.UseCases;
using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Mappers;
using MatchDayHub.Application.Validators;

/// <summary>
/// Controlador para gestionar partidos de fútbol
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MatchesController : ControllerBase
{
    private readonly GetMatchByIdUseCase _getByIdUseCase;
    private readonly GetAllMatchesUseCase _getAllUseCase;
    private readonly CreateMatchUseCase _createUseCase;
    private readonly UpdateMatchUseCase _updateUseCase;
    private readonly DeleteMatchUseCase _deleteUseCase;
    private readonly ILogger<MatchesController> _logger;

    public MatchesController(
        GetMatchByIdUseCase getByIdUseCase,
        GetAllMatchesUseCase getAllUseCase,
        CreateMatchUseCase createUseCase,
        UpdateMatchUseCase updateUseCase,
        DeleteMatchUseCase deleteUseCase,
        ILogger<MatchesController> logger)
    {
        _getByIdUseCase = getByIdUseCase;
        _getAllUseCase = getAllUseCase;
        _createUseCase = createUseCase;
        _updateUseCase = updateUseCase;
        _deleteUseCase = deleteUseCase;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene un partido por su ID
    /// </summary>
    /// <param name="id">ID del partido</param>
    /// <returns>Datos del partido</returns>
    /// <response code="200">Partido encontrado</response>
    /// <response code="404">Partido no encontrado</response>
    /// <response code="400">ID inválido</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(MatchResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MatchResponseDto>> GetById(int id)
    {
        if (id <= 0)
            return BadRequest("El ID debe ser un número positivo");

        _logger.LogInformation("Obteniendo partido con ID: {MatchId}", id);
        
        var match = await _getByIdUseCase.ExecuteAsync(id);
        if (match == null)
        {
            _logger.LogWarning("Partido no encontrado con ID: {MatchId}", id);
            return NotFound();
        }
        
        return Ok(MatchMapper.ToResponseDto(match));
    }

    /// <summary>
    /// Obtiene todos los partidos
    /// </summary>
    /// <returns>Lista de partidos</returns>
    /// <response code="200">Lista de partidos</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MatchResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MatchResponseDto>>> GetAll()
    {
        _logger.LogInformation("Obteniendo todos los partidos");
        
        var matches = await _getAllUseCase.ExecuteAsync();
        return Ok(matches.Select(MatchMapper.ToResponseDto));
    }

    /// <summary>
    /// Crea un nuevo partido
    /// </summary>
    /// <param name="dto">Datos del partido a crear</param>
    /// <returns>Partido creado</returns>
    /// <response code="201">Partido creado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    [HttpPost]
    [ProducesResponseType(typeof(MatchResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MatchResponseDto>> Create(CreateMatchDto dto)
    {
        if (dto == null)
            return BadRequest("Los datos del partido son requeridos");

        var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);
        if (!isValid)
        {
            _logger.LogWarning("Validación fallida al crear partido: {Error}", error);
            return BadRequest(error);
        }

        _logger.LogInformation("Creando nuevo partido: {HomeTeam} vs {AwayTeam}", dto.HomeTeam, dto.AwayTeam);
        
        var match = MatchMapper.ToDomainEntity(dto);
        var id = await _createUseCase.ExecuteAsync(match);
        match.Id = id;
        
        _logger.LogInformation("Partido creado exitosamente con ID: {MatchId}", id);
        return CreatedAtAction(nameof(GetById), new { id }, MatchMapper.ToResponseDto(match));
    }

    /// <summary>
    /// Actualiza un partido existente
    /// </summary>
    /// <param name="id">ID del partido a actualizar</param>
    /// <param name="dto">Datos actualizados del partido</param>
    /// <returns>Sin contenido</returns>
    /// <response code="204">Partido actualizado exitosamente</response>
    /// <response code="400">ID o datos inválidos</response>
    /// <response code="404">Partido no encontrado</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, CreateMatchDto dto)
    {
        if (id <= 0)
            return BadRequest("El ID debe ser un número positivo");

        if (dto == null)
            return BadRequest("Los datos del partido son requeridos");

        var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);
        if (!isValid)
        {
            _logger.LogWarning("Validación fallida al actualizar partido {MatchId}: {Error}", id, error);
            return BadRequest(error);
        }

        var existingMatch = await _getByIdUseCase.ExecuteAsync(id);
        if (existingMatch == null)
        {
            _logger.LogWarning("Intento de actualizar partido no encontrado: {MatchId}", id);
            return NotFound();
        }

        _logger.LogInformation("Actualizando partido con ID: {MatchId}", id);
        
        var match = MatchMapper.ToDomainEntity(dto);
        match.Id = id;
        await _updateUseCase.ExecuteAsync(match);
        
        _logger.LogInformation("Partido actualizado exitosamente: {MatchId}", id);
        return NoContent();
    }

    /// <summary>
    /// Elimina un partido
    /// </summary>
    /// <param name="id">ID del partido a eliminar</param>
    /// <returns>Sin contenido</returns>
    /// <response code="204">Partido eliminado exitosamente</response>
    /// <response code="400">ID inválido</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return BadRequest("El ID debe ser un número positivo");

        _logger.LogInformation("Eliminando partido con ID: {MatchId}", id);
        
        var existingMatch = await _getByIdUseCase.ExecuteAsync(id);
        if (existingMatch == null)
        {
            _logger.LogWarning("Intento de eliminar partido no encontrado: {MatchId}", id);
            return NotFound();
        }

        await _deleteUseCase.ExecuteAsync(id);
        
        _logger.LogInformation("Partido eliminado exitosamente: {MatchId}", id);
        return NoContent();
    }
}
