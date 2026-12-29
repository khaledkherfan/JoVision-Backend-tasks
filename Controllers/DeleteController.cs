using Microsoft.AspNetCore.Mvc;
using JoVisionBackend.Models;
using System.Text.Json;

namespace JoVisionBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeleteController : ControllerBase
    {
        private readonly string _uploadPath;
        public DeleteController(IWebHostEnvironment environment)
        {
            _uploadPath = Path.Combine(
                environment.ContentRootPath,
                "Uploads"
            );
        }

        [HttpGet]
        public async Task<IActionResult> Delete(
            [FromQuery] string? fileName,
            [FromQuery] string? fileOwner)
        {
            if (string.IsNullOrWhiteSpace(fileName) ||
                string.IsNullOrWhiteSpace(fileOwner))
            {
                return BadRequest("FileName and FileOwner are required.");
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
                    return BadRequest("Image or metadata does not exist.");
                }

                string json = await System.IO.File.ReadAllTextAsync(jsonPath);
                ImageMetadata? metadata =
                    JsonSerializer.Deserialize<ImageMetadata>(json);

                if (metadata == null)
                {
                    return StatusCode(
                        500,
                        "The image metadata is invalid."
                    );
                }

                if (!string.Equals(
                    metadata.Owner,
                    fileOwner.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return StatusCode(
                        403,
                        "You are not authorized to delete this image."
                    );
                }
                System.IO.File.Delete(imagePath);
                System.IO.File.Delete(jsonPath);

                return Ok("Image and metadata deleted successfully.");
            }
            catch
            {
                return StatusCode(
                    500,
                    "An internal server error occurred while deleting the image."
                );
            }
        }
    }
}