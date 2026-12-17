using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using Cereal_API.src.models;
using Cereal_API.src.services.Interfaces;

namespace Cereal_API.src.controllers;

[ApiController]
[Route("api/cereals")]
public class CerealController(
    ICerealService service,
    ICerealImportService importService,
    ICerealImageService imageService) : ControllerBase
{
    // GET: api/cereals
    // GET: api/cereals?fat=0&type=C
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetCereals([FromQuery] CerealFilter filter)
    {
        try
        {
            var cereals = await service.GetAllAsync(filter);

            return Ok(cereals);
        }
        catch(ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // GET: api/cereals/1
    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCerealById(int id)
    {
        var cereal = await service.GetByIdAsync(id);

        if (cereal == null)
        {
            return NotFound(new
            {
                message = $"Cereal with ID {id} was not found."
            });
        }

        return Ok(cereal);
    }

    // GET: api/cereals/{id}/image
    [AllowAnonymous]
    [HttpGet("{id}/image")]
    public async Task<IActionResult> GetCerealImage(int id)
    {
        var cereal = await service.GetByIdAsync(id);

        if (cereal == null)
        {
            return NotFound(new
            {
                message = $"Cereal with ID {id} was not found."
            });
        }

        var imagePath = imageService.GetImagePath(cereal.Mfr);

        //var imagePath = imageService.GetImagePath(cereal.Name); // <- for specific pictures.

        if (imagePath == null || !System.IO.File.Exists(imagePath))
        {
            return NotFound(new
            {
                message = "No image found for this cereal manufacturer."
            });
        }

        var contentType = Path.GetExtension(imagePath).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };

        return PhysicalFile(imagePath, contentType);
    }

    // POST: api/cereals
    [Authorize(Roles = "Admin, Editor")]
    [HttpPost]
    public async Task<IActionResult> SaveCereal([FromBody] Cereal cereal)
    {
        if (cereal.Id < 0)
        {
            return BadRequest(new
            {
                message = "ID cannot be negative."
            });
        }

        // Existing ID: Update the existing cereal.
        if (cereal.Id > 0)
        {
            var existingCereal = await service.GetByIdAsync(cereal.Id);

            if (existingCereal == null)
            {
                return BadRequest(new
                {
                    message = "You cannot choose an ID for a new cereal. " +
                              "Send the request without an ID to create a new cereal."
                });
            }

            await service.UpdateAsync(cereal.Id, cereal);

            return Ok(cereal);
        }

        // No ID: Create a new cereal.
        var newId = await service.CreateAsync(cereal);

        cereal.Id = newId;

        return CreatedAtAction(nameof(GetCerealById), new { id = newId }, cereal);
    }

    // POST: api/cereals/import
    [Authorize(Roles = "Admin")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportCereals()
    {
        try
        {
            var importedCount = await importService.ImportAsync();

            return Ok(new
            {
                message = "CSV import completed successfully.",
                imported = importedCount
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    // DELETE: api/cereals/1
    [Authorize(Roles = "Admin, Editor")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCereal(int id)
    {
        var deleted = await service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                message = $"Cereal with ID {id} was not found."
            });
        }

        return NoContent();
    }
}