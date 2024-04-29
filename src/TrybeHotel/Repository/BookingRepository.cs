using TrybeHotel.Models;
using TrybeHotel.Dto;
using Microsoft.EntityFrameworkCore;

namespace TrybeHotel.Repository
{
    public class BookingRepository : IBookingRepository
    {
        protected readonly ITrybeHotelContext _context;
        public BookingRepository(ITrybeHotelContext context)
        {
            _context = context;
        }

        public BookingResponse Add(BookingDtoInsert booking, string email)
        {
            var quantityGuest = _context.Rooms.Find(booking.RoomId)?.Capacity; 

            var guestQuant = booking.GuestQuant;

            Console.WriteLine("Guest quantity");

            if (quantityGuest < guestQuant)
            {
                throw new Exception("Guest quantity over room capacity");
            }

            var newBooking = new Booking
            {
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                GuestQuant = booking.GuestQuant,
                RoomId = booking.RoomId,
                UserId = _context.Users.First(u => u.Email == email).UserId
            };

            _context.Bookings.Add(newBooking);
            _context.SaveChanges();



            var bookingCreated = _context.Bookings.Include(b => b.Room).ThenInclude(r => r.Hotel).ThenInclude(h => h.City).Where(b => b.BookingId == newBooking.BookingId).FirstOrDefault();

            return new BookingResponse
            {
                BookingId = newBooking.BookingId,
                CheckIn = newBooking.CheckIn,
                CheckOut = newBooking.CheckOut,
                GuestQuant = newBooking.GuestQuant,
                Room = new RoomDto
                {
                    RoomId = bookingCreated.Room.RoomId,
                    Name = bookingCreated.Room.Name,
                    Capacity = bookingCreated.Room.Capacity,
                    Image = bookingCreated.Room.Image,
                    Hotel = new HotelDto
                    {
                        HotelId = bookingCreated.Room.Hotel.HotelId,
                        Name = bookingCreated.Room.Hotel.Name,
                        Address = bookingCreated.Room.Hotel.Address,
                        CityId = bookingCreated.Room.Hotel.CityId,
                        CityName = bookingCreated.Room.Hotel.City.Name,
                    }
                }
            };
        }

        public BookingResponse GetBooking(int bookingId, string email)
        {
           try{
                var booking = _context.Bookings.Include(b => b.Room).ThenInclude(r => r.Hotel).ThenInclude(h => h.City).Where(b => b.BookingId == bookingId).FirstOrDefault();
                var city = _context.Cities.Find(booking.Room.Hotel.CityId);

                var userId = _context.Users.First(u => u.Email == email).UserId;

                if (booking.UserId != userId)
                {
                    throw new Exception("Booking not found");
                }

                return new BookingResponse
                {
                    BookingId = booking.BookingId,
                    CheckIn = booking.CheckIn,
                    CheckOut = booking.CheckOut,
                    GuestQuant = booking.GuestQuant,
                    Room = new RoomDto
                {
                    RoomId = booking.Room.RoomId,
                    Name = booking.Room.Name,
                    Image = booking.Room.Image,
                    Capacity = booking.Room.Capacity,
                    Hotel = new HotelDto
                    {
                        HotelId = booking.Room.Hotel.HotelId,
                        Name = booking.Room.Hotel.Name,
                        Address = booking.Room.Hotel.Address,
                        CityId = city.CityId,
                        CityName = city.Name
                    }
                }
            };
           } catch (Exception e)
           {
               throw new Exception(e.Message);
           }
        }

        public Room GetRoomById(int RoomId)
        {
            throw new NotImplementedException();
        }
    }
}