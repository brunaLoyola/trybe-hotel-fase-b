using TrybeHotel.Models;
using TrybeHotel.Dto;
namespace TrybeHotel.Repository
{
    public class RoomRepository : IRoomRepository
    {
        protected readonly ITrybeHotelContext _context;
        public RoomRepository(ITrybeHotelContext context)
        {
            _context = context;
        }

        public IEnumerable<RoomDto> GetRooms(int HotelId)
        {
            throw new NotImplementedException();
        }

        public RoomDto AddRoom(Room room)
        {
            var newRoom = _context.Rooms.Add(room);
            _context.SaveChanges();

            var hotel = _context.Hotels.Find(room.HotelId);
            var city = _context.Cities.FirstOrDefault(c => c.CityId == hotel.CityId);
              return new RoomDto
            {
                RoomId = newRoom.Entity.RoomId,
                Name = newRoom.Entity.Name,
                Capacity = newRoom.Entity.Capacity,
                Image = newRoom.Entity.Image,
                Hotel = new HotelDto
                {
                    HotelId = hotel.HotelId,
                    Name = hotel.Name,
                    Address = hotel.Address,
                    CityId = city.CityId,
                    CityName = city.Name
                }
            };
        }

        public void DeleteRoom(int RoomId)
        {
            var room = _context.Rooms.Find(RoomId);
            _context.Rooms.Remove(room);
            _context.SaveChanges();
        }
    }
}