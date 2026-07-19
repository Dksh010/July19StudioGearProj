using July17.Data;
using July17.DTOs;
using July17.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace July17.Services
{
    public class GearServices : IGearServices
    {
        private readonly GearContext _gearContext;

        public GearServices(GearContext gearContextFromOutside )
        {
            _gearContext = gearContextFromOutside;
        }
        //addMethod
        public async Task<StudioGear> CreateNewGear ( CreateGearDTO createGearDTO )
        {
            var gearToBeAdded = new StudioGear
            {
                Category = createGearDTO.Category ,
                Name = createGearDTO.Name ,
                PurchasePrice = createGearDTO.PurchasePrice ,
                YearsOwned = createGearDTO.YearsOwned
            };
            await _gearContext.Gears.AddAsync( gearToBeAdded );
            await _gearContext.SaveChangesAsync();
            return gearToBeAdded;
        }
        //getMethod
        public async Task<IEnumerable<StudioGear>> GetALlGears ()
        {
            return await _gearContext.Gears.ToListAsync();

        }
        //getMethodByVal
        public async Task<DepreciatedValueDTO> GetGearByValue (int id )
        {
            var matchedGear = await _gearContext.Gears.FirstOrDefaultAsync( g => g.Id == id );

            if(matchedGear == null )
            {
                return null!;
            }

            //CalculationLogic
            var depreciationFactor = Math.Min( matchedGear.YearsOwned * 0.10m , 1 );
            decimal depreciatedPrice = matchedGear.PurchasePrice * ( 1 - depreciationFactor );

            //Mapping to a DTO to not pollute DB
            var matchedGearDTO = new DepreciatedValueDTO
            {
                Category = matchedGear.Category ,
                Id = matchedGear.Id ,
                Name = matchedGear.Name ,
                PurchasePrice = matchedGear.PurchasePrice ,
                YearsOwned = matchedGear.YearsOwned ,
                DepreciatedPrice = depreciatedPrice
            };

            return matchedGearDTO;
        }

        //deleteById
        public async Task<bool> DeleteAGear(int Id )
        {
            var matchedGear = await _gearContext.Gears.FindAsync( Id );
            if(matchedGear == null)
            {
                return false;
            }

            _gearContext.Gears.Remove( matchedGear );
            await _gearContext.SaveChangesAsync();
            return true;
        }
        //updateGear
        public async Task<StudioGear> UpdateGear (int id, UpdateGearDTO updatedGear )
        {
            var matchedGear = await _gearContext.Gears.FindAsync( id );
            if ( matchedGear == null )
            {
                return null!;
            }
            matchedGear.PurchasePrice = updatedGear.PurchasePrice;
            matchedGear.YearsOwned = updatedGear.YearsOwned;

            await _gearContext.SaveChangesAsync();
            return matchedGear;
        }
    }
}
