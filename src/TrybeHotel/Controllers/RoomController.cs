using Microsoft.AspNetCore.Mvc;
using TrybeHotel.Models;
using TrybeHotel.Repository;

namespace TrybeHotel.Controllers
{
    [ApiController]
    [Route("room")]
    public class RoomController : Controller
    {
        private readonly IRoomRepository _repository;
        public RoomController(IRoomRepository repository)
        {
            _repository = repository;
        }

        // 6. Desenvolva o endpoint GET /room/:hotelId
       [HttpGet("{hotelId}")]
public IActionResult GetRooms(int hotelId)
{
    try
    {
        var rooms = _repository.GetRooms(hotelId);
        return Ok(rooms);
    }
    catch (Exception e)
    {
        return StatusCode(500, "Internal server error: " + e.Message);
    }
}



        // 7. Desenvolva o endpoint POST /room
        [HttpPost]
public IActionResult PostRoom([FromBody] Room room)
{
    try
    {
        var newRoomDto = _repository.AddRoom(room);
        return Created("", newRoomDto);
    }
    catch (Exception e)
    {
        return StatusCode(500, "Internal server error: " + e.Message);
    }
}
        // 8. Desenvolva o endpoint DELETE /room/:roomId
        [HttpDelete("{RoomId}")]
        public IActionResult Delete(int RoomId)
        {
            _repository.DeleteRoom(RoomId);
            return NoContent();}
    }
}