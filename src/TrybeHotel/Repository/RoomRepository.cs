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

        // 6. Desenvolva o endpoint GET /room/:hotelId
        public IEnumerable<RoomDto> GetRooms(int hotelId)
{
    var rooms = _context.Rooms
        .Where(room => room.HotelId == hotelId)
        .Select(room => new RoomDto
        {
            RoomId = room.RoomId,
            Name = room.Name,
            Capacity = room.Capacity,
            Image = room.Image,
            Hotel = new HotelDto
            {
                HotelId = room.Hotel.HotelId,
                Name = room.Hotel.Name,
                Address = room.Hotel.Address,
                CityId = room.Hotel.City.CityId,
                CityName = room.Hotel.City.Name
            }
        }).ToList();

    return rooms;
}

        // 7. Desenvolva o endpoint POST /room
        public RoomDto AddRoom(Room room)
        {
            try
            {
                Hotel hotelExists = _context.Hotels.Find(room.HotelId) ?? throw new Exception("Hotel not Found");


                _context.Rooms.Add(room);
                _context.SaveChanges();

                var newRoom = _context.Rooms.First(e => e.RoomId == room.RoomId);
                var city = _context.Cities.First(e => e.CityId == hotelExists.CityId);
                var response = new RoomDto()
                {
                    RoomId = newRoom.RoomId,
                    Name = newRoom.Name,
                    Capacity = newRoom.Capacity,
                    Image = newRoom.Image,
                    Hotel = new HotelDto()
                    {
                        HotelId = hotelExists.HotelId,
                        Name = hotelExists.Name,
                        Address = hotelExists.Address,
                        CityName = city.Name,
                        CityId = city.CityId,
                    }
                };

                return response;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        // 8. Desenvolva o endpoint DELETE /room/:roomId
        public void DeleteRoom(int RoomId) {
            var room = _context.Rooms.FirstOrDefault(r => r.RoomId == RoomId)
                        ?? throw new Exception("Room Not Found");

            _context.Rooms.Remove(room);
            _context.SaveChanges();
        }
    }
}