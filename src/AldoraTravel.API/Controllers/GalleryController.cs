using AldoraTravel.API.Models;
using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldoraTravel.API.Controllers;

/// <summary>
/// Controller for managing gallery images including upload, retrieval, and deletion operations.
/// </summary>
[ApiController]
[Route("api/Gallery")]
public class GalleryController : ControllerBase
{
    private readonly IFileService _fileService;
    private readonly IImageService _imageService;

    /// <summary>
    /// Initializes a new instance of the <see cref="GalleryController"/> class.
    /// </summary>
    /// <param name="fileService">The file service for handling image uploads.</param>
    /// <param name="imageService">The image service.</param>
    public GalleryController(IFileService fileService, IImageService imageService)
    {
        _fileService = fileService;
        _imageService = imageService;
    }

    /// <summary>
    /// Retrieves a paginated list of all gallery images.
    /// </summary>
    /// <param name="page">The page number (default: 1).</param>
    /// <param name="pageSize">The number of items per page (default: 10).</param>
    /// <returns>A paginated list of gallery images.</returns>
    /// <response code="200">Returns the list of gallery images.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ImagesResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Image>>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        var imageCount = await _imageService.GetCountAsync();
        var images = await _imageService.GetAllAsync(page, pageSize);

        var result = new ImagesResponse { DataCount = imageCount, Images = images };

        return Ok(result);
    }

    /// <summary>
    /// Retrieves a specific gallery image by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the image.</param>
    /// <returns>The image if found.</returns>
    /// <response code="200">Returns the image.</response>
    /// <response code="404">If the image is not found.</response>
    [HttpGet("{id:guid}", Name = nameof(GetImageByIdAsync))]
    [ProducesResponseType(typeof(Image), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Image>> GetImageByIdAsync(Guid id)
    {
        var existingImage = await _imageService.GetByIdAsync(id);

        return Ok(existingImage);
    }

    /// <summary>
    /// Uploads a new image to the gallery.
    /// </summary>
    /// <param name="dto">The image upload data containing the image file.</param>
    /// <returns>The newly created image record.</returns>
    /// <response code="201">Returns the newly created image.</response>
    /// <response code="400">If the request data is invalid.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(Image), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Image>> CreateImageAsync([FromForm] CreateImageDto dto)
    {
        var newEntity = new Image
        {
            ImagePath = "temporary"
        };

        var imageName = $"{newEntity.Id}{Path.GetExtension(dto.Image.FileName)}";
        var imagePath = await _fileService.SaveFileAsync(dto.Image.OpenReadStream(), imageName, "Gallery");

        newEntity.ImagePath = imagePath;

        await _imageService.CreateAsync(newEntity);

        return CreatedAtRoute(nameof(GetImageByIdAsync), new { id = newEntity.Id }, newEntity);
    }

    /// <summary>
    /// Deletes a gallery image by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the image to delete.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="200">Image deleted successfully.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="404">If the image is not found.</response>
    [Authorize]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteImageByIdAsync(Guid id)
    {
        await _imageService.DeleteByIdAsync(id);

        return Ok();
    }

    /// <summary>
    /// Retrieves a list of popular gallery images.
    /// </summary>
    /// <returns>A list of popular gallery images.</returns>
    /// <response code="200">Returns the list of popular images.</response>
    [HttpGet("popular")]
    [ProducesResponseType(typeof(IEnumerable<Image>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Image>>> GetPopularOnes()
    {
        var images = await _imageService.GetPopularImagesAsync(10);

        return Ok(images);
    }
}
