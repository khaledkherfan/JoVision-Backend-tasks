using Microsoft.AspNetCore.Mvc;
using JoVisionBackend.Models;
using System.Text.Json;

namespace JoVisionBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UpdateController : ControllerBase
    {
        private readonly string _uploadPath;

        public UpdateController(IWebHostEnvironment environment)
        {
            _uploadPath = Path.Combine(
                environment.ContentRootPath,
                "Uploads"
            );
        }

        [HttpPost]
        public async Task<IActionResult> Update(
            [FromForm] IFormFile? image,
            [FromForm] string? owner)
        {
            if (image == null || image.Length == 0 ||
                string.IsNullOrWhiteSpace(owner))
            {
                return BadRequest("Image and Owner are required.");
            }

            string extension = Path.GetExtension(image.FileName);

            if (!extension.Equals(
                ".jpg",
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
                    return BadRequest("The image does not exist.");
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
                    owner.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return StatusCode(
                        403,
                        "You are not authorized to update this image."
                    );
                }
                await using (FileStream stream = new FileStream(
                    imagePath,
                    FileMode.Create,
                    FileAccess.Write))
                {
                    await image.CopyToAsync(stream);
                }
                metadata.LastModificationTime = DateTime.UtcNow;
                string updatedJson = JsonSerializer.Serialize(
                    metadata,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                await System.IO.File.WriteAllTextAsync(
                    jsonPath,
                    updatedJson
                );

                return Ok("Image updated successfully.");
            }
            catch
            {
                return StatusCode(
                    500,
                    "An internal server error occurred while updating the image."
                );
            }
        }
    }
}