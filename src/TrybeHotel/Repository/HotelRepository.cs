using TrybeHotel.Models;
using TrybeHotel.Dto;

namespace TrybeHotel.Repository
{
    public class HotelRepository : IHotelRepository
    {
        protected readonly ITrybeHotelContext _context;
        public HotelRepository(ITrybeHotelContext context)
        {
            _context = context;
        }

        // 4. Desenvolva o endpoint GET /hotel
        public IEnumerable<HotelDto> GetHotels()
        {
            var hotels = _context.Hotels.Select(hotel => new HotelDto
            {
                HotelId = hotel.HotelId,
                Name = hotel.Name,
                Address = hotel.Address,
                CityId = hotel.CityId,
                CityName = hotel.City.Name
            }).ToList();

            return hotels;
        }
        
        // 5. Desenvolva o endpoint POST /hotel
        public HotelDto AddHotel(Hotel hotel)
        {
        try
             {
                 _context.Hotels.Add(hotel);
                 _context.SaveChanges();

                 var hotelEntity = _context.Hotels.FirstOrDefault(h => h.HotelId == hotel.HotelId)
                                 ?? throw new Exception("Hotel Not Found");

                 var city = _context.Cities.FirstOrDefault(c => c.CityId == hotelEntity.CityId)
                             ?? throw new Exception("City Not Found");

                 var hotelDto = new HotelDto
                 {
                     HotelId = hotelEntity.HotelId,
                     Name = hotelEntity.Name,
                     Address = hotelEntity.Address,
                     CityId = city.CityId,
                     CityName = city.Name
                 };

                 return hotelDto;
             }
             catch (Exception e)
             {
                 throw new Exception(e.Message);
             }
         }
    }
}