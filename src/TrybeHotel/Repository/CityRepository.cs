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
            try{
                var cities = _context.Cities.ToList();
                var cityDtos = cities.Select(city => new CityDto{
                    CityId = city.CityId,
                    Name = city.Name,
                    });
                return cityDtos;
            }
            catch (Exception e){
                throw new Exception(e.Message);
            }
        }

        // 3. Desenvolva o endpoint POST /city
        public CityDto AddCity(City city){
            try{
                _context.Cities.Add(city);
                _context.SaveChanges();
                return MapToCityDto(city);
            }
            catch (Exception e){
                throw new Exception("Failed to add city: " + e.Message);
            }
        }

        private CityDto MapToCityDto(City city){
            return new CityDto{
                CityId = city.CityId,
                Name = city.Name,
            };
        }

    }
}