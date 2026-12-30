using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using BackendApi.Models;
using BackendApi.Persistence;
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
            .Select(s => new SavedProviderDto
            {
                Id = s.Id,
                SavedAt = s.SavedAt,
                Provider = new ProviderDto
                {
                    Npi = s.Provider.Npi,
                    FirstName = s.Provider.FirstName,
                    LastName = s.Provider.LastName,
                    Credential = s.Provider.Credential,
                    TaxonomyCode = s.Provider.TaxonomyCode,
                    Specialty = s.Provider.Specialty,
                    City = s.Provider.City,
                    State = s.Provider.State,
                    PostalCode = s.Provider.PostalCode,
                    Phone = s.Provider.Phone
                }
            })
            .ToListAsync();

            return Ok(saved);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SavedProvider>> GetSavedRow(int id)
        {   
            // FindAsync searches row by primary ID, so only 1 row max will return
            var row = await context.SavedProviders.FindAsync(id);
            if (row == null) return NotFound();
            return Ok(row);
        }

        [HttpPost]
        public async Task<ActionResult<SavedProviderDto>> CreateSavedRow([FromBody] SavedRequest rowInfo)
        {
            // Must have Npi and userId fields, as required in definition

            // query for provider
            var provider = await context.Providers.FirstOrDefaultAsync(u=> u.Npi == rowInfo.ProviderNpi);
            // return 404 if provider is not found
            if (provider == null) return NotFound("Error- No provider with given NPI found.");
        
            // Now check if row exists previously:
            var row = await context.SavedProviders.AnyAsync(p => p.ProviderNpi == rowInfo.ProviderNpi && p.UserId == rowInfo.UserId);
            if (row == true) return Conflict("A row with this provider already exists.");

            // Create row and push to DB
            var new_object = new SavedProvider{
                ProviderNpi = rowInfo.ProviderNpi,
                UserId = rowInfo.UserId,
                Provider = provider
                };  
            context.SavedProviders.Add(new_object);
            await context.SaveChangesAsync();
            // Return a SavedProviderDto for the new row
            var return_row = new SavedProviderDto
            {
                Id = new_object.Id,
                SavedAt = new_object.SavedAt,  
                Provider = new ProviderDto
                {
                    Npi = new_object.Provider.Npi,
                    FirstName = new_object.Provider.FirstName,
                    LastName = new_object.Provider.LastName,
                    Credential = new_object.Provider.Credential,
                    TaxonomyCode = new_object.Provider.TaxonomyCode,
                    Specialty = new_object.Provider.Specialty,
                    City = new_object.Provider.City,
                    State = new_object.Provider.State,
                    PostalCode = new_object.Provider.PostalCode,
                    Phone = new_object.Provider.Phone
                }
            };
            
            return CreatedAtAction(
                actionName: nameof(GetSavedRow),
                routeValues: new {id = new_object.Id},
                value: return_row
            );
        
        }

        [HttpDelete("{row_id}")]
        public async Task<IActionResult> DeleteSavedRow(int row_id)
        {
            // Deletes row by row_id, meaning it must have a valid id and must know id.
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


        // [HttpPut("{row_id}")]
        // public async Task<ActionResult<SavedProvider>> UpdateSavedRow(string row_id, [FromBody] UpdateRequest update_body)
        // {
        //     // Finds row, if exists
        //     var row = await context.SavedProviders.Include(r=> r.Provider).FirstOrDefaultAsync(r => r.Id == row_id);
        //     if (row == null) return NotFound(new {Error = "No saved provider was found."});

        //     // now we can update row 
        //     row.UserNote = update_body.UserNote;
        //     await context.SaveChangesAsync();

        //     var return_info = new SavedProviderDto
        //     {
        //         Id = row.Id,
        //         Npi = row.Npi, 
        //         ProviderName = row.Provider.FirstName + " " + row.Provider.LastName,
        //         SavedAt = row.SavedAt,  
        //         UserNote = row.UserNote,
        //         UserId = row.UserId
        //     };
        //     return Ok(return_info);
        // }

