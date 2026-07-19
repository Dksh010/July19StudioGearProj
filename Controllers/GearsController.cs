using July17.DTOs;
using July17.Models;
using July17.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace July17.Controllers
{
    [Route( "api/[controller]" )]
    [ApiController]
    public class GearsController : ControllerBase
    {
        private readonly IGearServices _gearServices;
        public GearsController ( IGearServices gearServiceFromOutside )
        {
            _gearServices = gearServiceFromOutside;
        }

        [HttpPost( "add" )]
        public async Task<ActionResult<StudioGear>> AddNewGear ( [FromBody] CreateGearDTO newGear )
        {
            if ( !ModelState.IsValid )
            {
                return BadRequest( ModelState );
            }
            var result = await _gearServices.CreateNewGear( newGear );
            return Ok( result );
        }
        [HttpGet( "list" )]
        public async Task<ActionResult<IEnumerable<StudioGear>>> GetAllGears ()
        {
            var result = await _gearServices.GetALlGears();

            if ( result == null )
            {
                return NotFound();
            }

            return Ok( new
            {
                Message = "Success" ,
                Data = result
            } );
        }
        [HttpGet( "cost/{Id}" )]
        public async Task<ActionResult<DepreciatedValueDTO>> GetDepreciatedValue (int Id )
        {
            if(Id <= 0 )
            {
                return BadRequest( "The ID needs to be greated than 0" );
            }
            var result = await _gearServices.GetGearByValue( Id );
            if(result == null )
            {
                return NotFound();
            }
            return Ok( result );
        }
        [HttpDelete("remove/{Id}")]
        public async Task<IActionResult> RemoveAGear (int Id )
        {
            if( Id <= 0 )
            {
                return BadRequest( "The Id needs to be greater than 0" );
            }

            var result = await _gearServices.DeleteAGear( Id );

            if(result == false )
            {
                return NotFound();
            }
            return Ok( new {
            Message = $"The gear with the Id {Id} has been deleted",
            Data = result
            } );
        }

        [HttpPut("update/{Id}")]
        public async Task<ActionResult<StudioGear>> UpdateGear (int Id, [FromBody] UpdateGearDTO updatedGear)
        {
            if ( !ModelState.IsValid )
            {
                return BadRequest( ModelState );
            }
            if ( Id <= 0 )
            {
                return BadRequest( "The Id needs to be greater than 0" );
            }
            var result = await _gearServices.UpdateGear( Id , updatedGear );

            if(result == null )
            {
                return NotFound("The gear with the Id could not be found");
            }

            return Ok( result );
        }
    }
}
