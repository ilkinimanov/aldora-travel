using AldoraTravel.API.DTO;
using AldoraTravel.API.Models;
using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldoraTravel.API.Controllers;

/// <summary>
/// Controller for managing travel destinations including CRUD operations and popular destination retrieval.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DestinationController : ControllerBase
{
    private readonly IDestinationService _destinationService;
    private readonly IFileService _fileService;

    /// <summary>
    /// Initializes a new instance of the <see cref="DestinationController"/> class.
    /// </summary>
    /// <param name="destinationService">The destination service.</param>
    /// <param name="fileService">The file service for handling image uploads.</param>
    public DestinationController(IDestinationService destinationService, IFileService fileService)
    {
        _destinationService = destinationService;
        _fileService = fileService;
    }

    /// <summary>
    /// Retrieves a paginated list of all destinations.
    /// </summary>
    /// <param name="page">The page number (default: 1).</param>
    /// <param name="pageSize">The number of items per page (default: 10).</param>
    /// <returns>A paginated list of destinations.</returns>
    /// <response code="200">Returns the list of destinations.</response>
    [HttpGet]
    [ProducesResponseType(typeof(DestinationsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DestinationsResponse>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        var destinations = await _destinationService.GetAllAsync(page, pageSize);
        var destinationsCount = await _destinationService.GetCountAsync();

        var result = new DestinationsResponse { DataCount = destinationsCount, Destinations = destinations };

        return Ok(result);
    }

    /// <summary>
    /// Retrieves a specific destination by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the destination.</param>
    /// <returns>The destination if found.</returns>
    /// <response code="200">Returns the destination.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="404">If the destination is not found.</response>
    [Authorize]
    [HttpGet("{id:guid}", Name = nameof(GetDestinationByIdAsync))]
    [ProducesResponseType(typeof(Destination), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Destination?>> GetDestinationByIdAsync(Guid id)
    {
        var existingDestination = await _destinationService.GetByIdAsync(id);

        return Ok(existingDestination);
    }

    /// <summary>
    /// Creates a new destination with an uploaded image.
    /// </summary>
    /// <param name="dto">The destination data including multilingual titles, countries, cities, and image.</param>
    /// <returns>The newly created destination.</returns>
    /// <response code="201">Returns the newly created destination.</response>
    /// <response code="400">If the request data is invalid.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(Destination), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Destination>> CreateDestinationAsync([FromForm] CreateDestinationDto dto)
    {
        var newEntity = new Destination
        {
            Title_en = dto.Title_en,
            Title_ru = dto.Title_ru,
            Title_tr = dto.Title_tr,

            Country_en = dto.Country_en,
            Country_ru = dto.Country_ru,
            Country_tr = dto.Country_tr,

            City_en = dto.City_en,
            City_ru = dto.City_ru,
            City_tr = dto.City_tr,
            ImagePath = "temporary",
        };

        var imageName = $"{newEntity.Id}{Path.GetExtension(dto.Image.FileName)}";
        var imagePath = await _fileService.SaveFileAsync(dto.Image.OpenReadStream(), imageName, "Destinations");

        newEntity.ImagePath = imagePath;

        var newDestination = await _destinationService.CreateAsync(newEntity);

        return CreatedAtRoute(nameof(GetDestinationByIdAsync), new { id = newDestination?.Id }, newDestination);
    }

    /// <summary>
    /// Updates an existing destination by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the destination to update.</param>
    /// <param name="dto">The updated destination data including multilingual titles, countries, cities, and image.</param>
    /// <returns>The updated destination.</returns>
    /// <response code="200">Returns the updated destination.</response>
    /// <response code="400">If the request data is invalid.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="404">If the destination is not found.</response>
    [Authorize]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Destination), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Destination>> UpdateDestinationById(Guid id, [FromForm] UpdateDestinationDto dto)
    {
        var updatedEntity = new Destination
        {
            Id = id,
            Title_en = dto.Title_en,
            Title_ru = dto.Title_ru,
            Title_tr = dto.Title_tr,
            Country_en = dto.Country_en,
            Country_ru = dto.Country_ru,
            Country_tr = dto.Country_tr,
            City_en = dto.City_en,
            City_ru = dto.City_ru,
            City_tr = dto.City_tr,

            ImagePath = "temporary",
        };

        var imageName = $"{updatedEntity.Id}{Path.GetExtension(dto.Image.FileName)}";
        var imagePath = await _fileService.SaveFileAsync(dto.Image.OpenReadStream(), imageName, "Destinations");

        updatedEntity.ImagePath = imagePath;

        var updatedDestination = await _destinationService.UpdateAsync(updatedEntity);

        return Ok(updatedDestination);
    }

    /// <summary>
    /// Deletes a destination by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the destination to delete.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="200">Destination deleted successfully.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="404">If the destination is not found.</response>
    [Authorize]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteDestinationByIdAsync(Guid id)
    {
        await _destinationService.DeleteByIdAsync(id);

        return Ok();
    }

    /// <summary>
    /// Retrieves a list of popular destinations.
    /// </summary>
    /// <returns>A list of popular destinations.</returns>
    /// <response code="200">Returns the list of popular destinations.</response>
    [HttpGet("popular")]
    [ProducesResponseType(typeof(IEnumerable<Destination>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Destination>>> GetPopularOnes()
    {
        var destinations = await _destinationService.GetPopularDestinationsAsync(10);

        return Ok(destinations);
    }
}

