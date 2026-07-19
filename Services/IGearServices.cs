using July17.DTOs;
using July17.Models;
using Microsoft.AspNetCore.Mvc;

namespace July17.Services
{
    public interface IGearServices
    {
        public Task<StudioGear> CreateNewGear ( CreateGearDTO createGearDTO );
        public Task<IEnumerable<StudioGear>> GetALlGears ();
        public Task<DepreciatedValueDTO> GetGearByValue ( int id );
        public Task<bool> DeleteAGear ( int Id );
        public Task<StudioGear> UpdateGear ( int id , UpdateGearDTO updatedGear );
    }
}
