using TrybeHotel.Models;
using TrybeHotel.Dto;
namespace TrybeHotel.Repository
{
    public class CityRepository : ICityRepository
    {
        protected readonly ITrybeHotelContext _context;
        public CityRepository(ITrybeHotelContext context)
        {
            _context = context;
        }

        // 2. Desenvolva o endpoint GET /city
        public IEnumerable<CityDto> GetCities()
        {
            var list = _context.Cities.ToList();

            return list.Select(c => new CityDto
            {
                CityId = c.CityId,
                Name = c.Name
            });
        }

        // 3. Desenvolva o endpoint POST /city
        public CityDto AddCity(City city)
        {
            var newCity =_context.Cities.Add(city);

            _context.SaveChanges();

            return new CityDto
            {
                CityId = newCity.Entity.CityId,
                Name = newCity.Entity.Name,
            };
        }

    }
}