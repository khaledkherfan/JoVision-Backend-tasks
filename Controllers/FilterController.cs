using Microsoft.AspNetCore.Mvc;
using JoVisionBackend.Models;
using System.Text.Json;

namespace JoVisionBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilterController : ControllerBase
    {
        private readonly string _uploadPath;

        public FilterController(IWebHostEnvironment environment)
        {
            _uploadPath = Path.Combine(
                environment.ContentRootPath,
                "Uploads"
            );
        }

        [HttpPost]
        public async Task<IActionResult> Filter(
            [FromForm] DateTime? creationDate,
            [FromForm] DateTime? modificationDate,
            [FromForm] string? owner,
            [FromForm] string? filterType)
        {
            if (string.IsNullOrWhiteSpace(filterType) ||
                !Enum.TryParse<FilterType>(
                    filterType,
                    true,
                    out FilterType selectedFilter) ||
                !Enum.IsDefined(selectedFilter))
            {
                return BadRequest("Invalid FilterType.");
            }

            switch (selectedFilter)
            {
                case FilterType.ByModificationDate:
                    if (!modificationDate.HasValue)
                    {
                        return BadRequest(
                            "ModificationDate is required."
                        );
                    }
                    break;

                case FilterType.ByCreationDateDescending:
                case FilterType.ByCreationDateAscending:
                    if (!creationDate.HasValue)
                    {
                        return BadRequest(
                            "CreationDate is required."
                        );
                    }
                    break;

                case FilterType.ByOwner:
                    if (string.IsNullOrWhiteSpace(owner))
                    {
                        return BadRequest("Owner is required.");
                    }
                    break;
            }

            try
            {
                if (!Directory.Exists(_uploadPath))
                {
                    return Ok(Array.Empty<JsonData>());
                }

                List<ImageMetadata> metadataList =
                    await ReadAllMetadata();
                IEnumerable<ImageMetadata> filteredFiles =
                    metadataList;

                switch (selectedFilter)
                {
                    case FilterType.ByModificationDate:

                        filteredFiles = metadataList.Where(file =>
                            file.LastModificationTime <
                            modificationDate!.Value
                        );
                        break;

                    case FilterType.ByCreationDateDescending:

                        filteredFiles = metadataList
                            .Where(file =>
                                file.CreationTime > creationDate!.Value)
                            .OrderByDescending(file =>
                                file.CreationTime);

                        break;

                    case FilterType.ByCreationDateAscending:
                        filteredFiles = metadataList
                            .Where(file =>
                                file.CreationTime > creationDate!.Value)
                            .OrderBy(file =>
                                file.CreationTime);

                        break;

                    case FilterType.ByOwner:

                        filteredFiles = metadataList.Where(file =>
                            string.Equals(
                                file.Owner,
                                owner!.Trim(),
                                StringComparison.OrdinalIgnoreCase
                            )
                        );

                        break;
                }
                JsonData[] result = filteredFiles
                    .Select(file => new JsonData
                    {
                        FileName = file.FileName,
                        Owner = file.Owner
                    }).ToArray();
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
                    "An internal server error occurred while filtering files."
                );
            }
        }
        private async Task<List<ImageMetadata>> ReadAllMetadata()
        {
            List<ImageMetadata> metadataList = new();
            string[] jsonFiles = Directory.GetFiles(
                _uploadPath,
                "*.json"
            );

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
            return metadataList;
        }
    }
}