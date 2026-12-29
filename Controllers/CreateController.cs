using Microsoft.AspNetCore.Mvc;
using JoVisionBackend.Models;
using System.Text.Json;

namespace JoVisionBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CreateController : ControllerBase
    {
        private readonly string _uploadPath;

        public CreateController(IWebHostEnvironment environment)
        {
            _uploadPath = Path.Combine(
                environment.ContentRootPath,
                "Uploads"
            );
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm] IFormFile? image,
            [FromForm] string? owner)
        {
            if (image == null || image.Length == 0 ||
                string.IsNullOrWhiteSpace(owner))
            {
                return BadRequest("Image and Owner are required.");
            }

            string extension = Path.GetExtension(image.FileName);
            if (!extension.Equals(".jpg",
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only JPG images are accepted.");
            }

            string fileName = Path.GetFileName(image.FileName);

            if (string.IsNullOrWhiteSpace(fileName))
            {
                return BadRequest("Invalid file name.");
            }

            try
            {
                Directory.CreateDirectory(_uploadPath);

                string imagePath = Path.Combine(_uploadPath, fileName);

                string jsonPath = Path.Combine(
                    _uploadPath,
                    Path.GetFileNameWithoutExtension(fileName) + ".json"
                );

                if (System.IO.File.Exists(imagePath) ||
                    System.IO.File.Exists(jsonPath))
                {
                    return BadRequest("A file with this name already exists.");
                }

                DateTime now = DateTime.UtcNow;

                ImageMetadata metadata = new ImageMetadata
                {
                    FileName = fileName,
                    Owner = owner.Trim(),
                    CreationTime = now,
                    LastModificationTime = now
                };

                await using (FileStream stream = new FileStream(
                    imagePath,
                    FileMode.CreateNew))
                {
                    await image.CopyToAsync(stream);
                }

                string json = JsonSerializer.Serialize(
                    metadata,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                await System.IO.File.WriteAllTextAsync(jsonPath, json);

                return Created(
                    $"/api/Delete?fileName={Uri.EscapeDataString(fileName)}",
                    metadata
                );
            }
            catch
            {
                return StatusCode(
                    500,
                    "An internal server error occurred while uploading the image."
                );
            }
        }
    }
}