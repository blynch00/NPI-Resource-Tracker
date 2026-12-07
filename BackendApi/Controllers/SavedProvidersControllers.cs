using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using BackendApi.Models;
using BackendApi.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Controllers
{
    [Route("saved")]  
    [ApiController]
    public class SavedProvidersController(AppDbContext context) : ControllerBase
    {
   
        [HttpGet]
        public async Task<ActionResult<List<SavedProvider>>> GetSavedTable()
        {

            var saved =  await context.SavedProviders
            .AsNoTracking()
            .Select(s => new SavedProviderDto
            {
                Id = s.Id,
                Npi = s.Npi,
                UserId = s.UserId,
                SavedAt = s.SavedAt,
                ProviderName = s.Provider.FirstName + " " + s.Provider.LastName,
                UserNote = s.UserNote
            })
            .ToListAsync();

            return Ok(saved);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SavedProvider>> GetSavedRow(string id)
        {
            var row = await context.SavedProviders.FindAsync(id);
            if (row == null) return NotFound();
            return Ok(row);
        }

        [HttpPost]
        public async Task<ActionResult<SavedProviderDto>> CreateSavedRow([FromBody] SavedRequest rowInfo)
        {
            // Must have Npi and userId fields, as required in definition

            // query for provider
            var provider = await context.Providers.FirstOrDefaultAsync(u=> u.Npi == rowInfo.Npi);
            // return 404 if provider is not found
            if (provider == null) return NotFound("Error- No provider with given NPI found.");
        
            // Now check if row exists previously:
            var row = await context.SavedProviders.AnyAsync(p => p.Npi == rowInfo.Npi && p.UserId == rowInfo.UserId);
            if (row == true) return Conflict("A row with this provider already exists.");

            // Create row and push to DB
            var new_object = new SavedProvider{
                Npi = rowInfo.Npi,
                UserId = rowInfo.UserId,
                UserNote = rowInfo.UserNote,
                Provider = provider
                };  
            context.SavedProviders.Add(new_object);
            await context.SaveChangesAsync();
            // Return a SavedProviderDto for the new row
            var return_row = new SavedProviderDto
            {
                Id = new_object.Id,
                Npi = new_object.Npi,
                ProviderName = new_object.Provider.FirstName + " " + new_object.Provider.LastName,
                SavedAt = new_object.SavedAt,  
                UserNote = new_object.UserNote,
                UserId = new_object.UserId
            };
            
            return CreatedAtAction(
                actionName: nameof(GetSavedRow),
                routeValues: new {id = new_object.Id},
                value: return_row
            );
        
        
        }


        [HttpPut("{row_id}")]
        public async Task<ActionResult<SavedProvider>> UpdateSavedRow(string row_id, [FromBody] UpdateRequest update_body)
        {
            // Finds row, if exists
            var row = await context.SavedProviders.Include(r=> r.Provider).FirstOrDefaultAsync(r => r.Id == row_id);
            if (row == null) return NotFound(new {Error = "No saved provider was found."});

            // now we can update row 
            row.UserNote = update_body.UserNote;
            await context.SaveChangesAsync();

            var return_info = new SavedProviderDto
            {
                Id = row.Id,
                Npi = row.Npi, 
                ProviderName = row.Provider.FirstName + " " + row.Provider.LastName,
                SavedAt = row.SavedAt,  
                UserNote = row.UserNote,
                UserId = row.UserId
            };
            return Ok(return_info);
        }



        [HttpDelete("{row_id}")]
        public async Task<IActionResult> DeleteSavedRow(string row_id)
        {
            // Check if row exists in table
            var row = await context.SavedProviders.FirstOrDefaultAsync(r => r.Id == row_id);
            if (row == null) return NotFound(new {Error = "No row of this Id was found."});

            // Delete row and return 204
            context.SavedProviders.Remove(row);
            await context.SaveChangesAsync();

            return NoContent();

        }
    }
}
