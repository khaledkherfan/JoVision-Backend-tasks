using Microsoft.AspNetCore.Mvc;
using JoVisionBackend.Models;
using System.Text.Json;

namespace JoVisionBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RetrieveController : ControllerBase
    {
        private readonly string _uploadPath;
        public RetrieveController(IWebHostEnvironment environment)
        {
            _uploadPath = Path.Combine(
                environment.ContentRootPath,
                "Uploads"
            );
        }

        [HttpGet]
        public async Task<IActionResult> Retrieve(
            [FromQuery] string? fileName,
            [FromQuery] string? fileOwner)
        {
            if (string.IsNullOrWhiteSpace(fileName) ||
                string.IsNullOrWhiteSpace(fileOwner))
            {
                return BadRequest(
                    "FileName and FileOwner are required."
                );
            }

            if (Path.GetFileName(fileName) != fileName ||
                !Path.GetExtension(fileName).Equals(
                    ".jpg",
                    StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Invalid file name.");
            }

            try
            {
                string imagePath = Path.Combine(
                    _uploadPath,
                    fileName
                );

                string jsonPath = Path.Combine(
                    _uploadPath,
                    Path.GetFileNameWithoutExtension(fileName) + ".json"
                );

                if (!System.IO.File.Exists(imagePath) ||
                    !System.IO.File.Exists(jsonPath))
                {
                    return NotFound("Image not found.");
                }

                string json = await System.IO.File.ReadAllTextAsync(jsonPath);
                ImageMetadata? metadata =
                    JsonSerializer.Deserialize<ImageMetadata>(json);

                if (metadata == null)
                {
                    return StatusCode(
                        500,
                        "Image metadata is invalid."
                    );
                }
                if (!string.Equals(
                    metadata.Owner,
                    fileOwner.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return StatusCode(
                        403,
                        "You are not authorized to retrieve this image."
                    );
                }

                return PhysicalFile(
                    imagePath,
                    "image/jpeg",
                    fileName
                );
            }
            catch
            {
                return StatusCode(
                    500,
                    "An internal server error occurred while retrieving the image."
                );
            }
        }
    }
}