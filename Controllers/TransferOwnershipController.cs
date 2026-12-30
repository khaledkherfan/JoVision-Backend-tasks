using Microsoft.AspNetCore.Mvc;
using JoVisionBackend.Models;
using System.Text.Json;

namespace JoVisionBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransferOwnershipController : ControllerBase
    {
        private readonly string _uploadPath;

        public TransferOwnershipController(
            IWebHostEnvironment environment)
        {
            _uploadPath = Path.Combine(
                environment.ContentRootPath,
                "Uploads"
            );
        }

        [HttpGet]
        public async Task<IActionResult> TransferOwnership(
            [FromQuery] string? oldOwner,
            [FromQuery] string? newOwner)
        {
            if (string.IsNullOrWhiteSpace(oldOwner) ||
                string.IsNullOrWhiteSpace(newOwner))
            {
                return BadRequest(
                    "OldOwner and NewOwner are required."
                );
            }

            oldOwner = oldOwner.Trim();
            newOwner = newOwner.Trim();

            if (string.Equals(
                oldOwner,
                newOwner,
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(
                    "OldOwner and NewOwner must be different."
                );
            }

            try
            {
                if (!Directory.Exists(_uploadPath))
                {
                    return Ok(Array.Empty<JsonData>());
                }

                string[] jsonFiles = Directory.GetFiles(
                    _uploadPath,
                    "*.json"
                );

                List<ImageMetadata> metadataList = new();
                foreach (string jsonFile in jsonFiles)
                {
                    string json =
                        await System.IO.File.ReadAllTextAsync(jsonFile);

                    ImageMetadata? metadata =
                        JsonSerializer.Deserialize<ImageMetadata>(json);

                    if (metadata != null)
                    {
                        metadataList.Add(metadata);
                    }
                }

                List<ImageMetadata> filesToTransfer =
                    metadataList.Where(file =>
                        string.Equals(
                            file.Owner,
                            oldOwner,
                            StringComparison.OrdinalIgnoreCase
                        )
                    ).ToList();

                foreach (ImageMetadata metadata in filesToTransfer)
                {
                    metadata.Owner = newOwner;

                    string jsonPath = Path.Combine(
                        _uploadPath,
                        Path.GetFileNameWithoutExtension(
                            metadata.FileName
                        ) + ".json"
                    );

                    string updatedJson = JsonSerializer.Serialize(
                        metadata,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        }
                    );

                    await System.IO.File.WriteAllTextAsync(
                        jsonPath,
                        updatedJson
                    );
                }
                List<JsonData> result = metadataList
                    .Where(file =>
                        string.Equals(
                            file.Owner,
                            newOwner,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                    .Select(file => new JsonData
                    {
                        FileName = file.FileName,
                        Owner = file.Owner
                    })
                    .ToList();

                return Ok(result);
            }
            catch (JsonException)
            {
                return StatusCode(
                    500,
                    "One or more metadata files contain invalid JSON."
                );
            }
            catch
            {
                return StatusCode(
                    500,
                    "An internal server error occurred while transferring ownership."
                );
            }
        }
    }
}