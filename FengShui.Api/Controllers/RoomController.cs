//-------the game's rooms plus the ones players make for themselves
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FengShui.Api.Auth;
using FengShui.Api.DTOs;
using FengShui.Api.Mapping;
using FengShui.Api.Models;
using FengShui.Api.Repositories;
using FengShui.Api.RulesEngine;
using FengShui.Api.Validation;

namespace FengShui.Api.Controllers
{
    /// <summary>
    /// the game's rooms and the ones players make, plus the bagua map
    /// </summary>
    /// <param name="rooms">where rooms are stored</param>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoomController(IRoomRepository rooms) : ControllerBase
    {
        /// <summary>
        /// see the game's rooms plus your own, or only your own ones
        /// </summary>
        /// <param name="mine">true to only get rooms you made</param>
        /// <returns>the rooms</returns>
        /// <response code="200">the list, can be empty</response>
        /// <response code="401">no api key sent</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomDTO>>> GetRooms(bool mine)
        {
            //---the admin has no player id, 0 matches nobody so they just get the game's rooms
            var playerId = User.GetPlayerId();
            var found = await rooms.GetVisibleToAsync(playerId ?? 0, mine);
            return found.Select(r => r.ToDto(playerId)).ToList();
        }

        /// <summary>
        /// see one room, its size, door, window and which way is north
        /// </summary>
        /// <param name="id">room id</param>
        /// <returns>the room</returns>
        /// <response code="200">found it</response>
        /// <response code="401">no api key sent</response>
        /// <response code="404">no room with that id, or it's someone else's</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomDTO>> GetRoom(int id)
        {
            var room = await rooms.GetByIdAsync(id);
            if (room == null || !CanSee(room))
                return NotFound();

            return room.ToDto(User.GetPlayerId());
        }

        /// <summary>
        /// get the bagua map for a room, the 9 life areas and where each one sits
        /// </summary>
        /// <param name="id">room id</param>
        /// <returns>the 9 areas, turned so knowledge, career and helpful people are on the door wall</returns>
        /// <response code="200">the 9 areas, far row first</response>
        /// <response code="401">no api key sent</response>
        /// <response code="404">no room with that id, or it's someone else's</response>
        [HttpGet("{id}/bagua")]
        public async Task<ActionResult<IEnumerable<BaguaAreaDTO>>> GetBagua(int id)
        {
            var room = await rooms.GetByIdAsync(id);
            if (room == null || !CanSee(room))
                return NotFound();

            return BaguaMap.Boxes(room).Select(b => b.ToDto()).ToList();
        }

        /// <summary>
        /// make a room, the admin makes one of the game's rooms, a player makes their own
        /// </summary>
        /// <param name="room">name, kind, size, door, window and north wall</param>
        /// <returns>the room that was made</returns>
        /// <response code="201">room made</response>
        /// <response code="400">missing name, unknown kind, size out of range, or the door or window doesn't fit on its wall</response>
        /// <response code="401">no api key sent</response>
        [HttpPost]
        public async Task<ActionResult<RoomDTO>> PostRoom(RoomCreateDTO room)
        {
            var error = RoomValidator.Validate(room);
            if (error != null)
                return BadRequest(error);

            var made = new Room();
            room.CopyTo(made);
            //------no player id means it's one of the game's rooms
            made.PlayerId = User.IsAdmin() ? null : User.GetPlayerId();
            await rooms.AddAsync(made);

            return CreatedAtAction(nameof(GetRoom), new { id = made.Id }, made.ToDto(User.GetPlayerId()));
        }

        /// <summary>
        /// change a room, players change their own, the admin changes the game's
        /// </summary>
        /// <param name="id">room id</param>
        /// <param name="room">the new details</param>
        /// <response code="204">changed</response>
        /// <response code="400">bad size, door or window, or it would get smaller while layouts are saved in it</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">it's not your room</response>
        /// <response code="404">no room with that id, or it's someone else's</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRoom(int id, RoomUpdateDTO room)
        {
            var error = RoomValidator.Validate(room);
            if (error != null)
                return BadRequest(error);

            var existing = await rooms.GetByIdAsync(id);
            if (existing == null || !CanSee(existing))
                return NotFound();
            if (!CanChange(existing))
                return Forbid();

            //----pieces already placed could end up outside the walls if the room shrinks
            var usage = await rooms.GetUsageAsync(id);
            if (usage.HasLayouts && (room.Cols < existing.Cols || room.Rows < existing.Rows))
                return BadRequest("layouts are already saved in this room, so it can only get bigger");

            room.CopyTo(existing);
            await rooms.UpdateAsync(existing);

            return NoContent();
        }

        /// <summary>
        /// delete a room, players delete their own, the admin deletes the game's
        /// </summary>
        /// <param name="id">room id</param>
        /// <response code="204">deleted, with any layouts saved in it</response>
        /// <response code="400">clients still have requests for it</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">it's not your room</response>
        /// <response code="404">no room with that id, or it's someone else's</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var existing = await rooms.GetByIdAsync(id);
            if (existing == null || !CanSee(existing))
                return NotFound();
            if (!CanChange(existing))
                return Forbid();

            var usage = await rooms.GetUsageAsync(id);
            if (usage.HasRequests)
                return BadRequest("clients still have requests for this room, delete those first");

            //---layouts and their pieces cascade with the room
            await rooms.DeleteAsync(existing);
            return NoContent();
        }

        //------the game's rooms are for everyone, a player's own room only for them (and the admin)
        private bool CanSee(Room room)
        {
            return room.PlayerId == null || User.IsAdmin() || room.PlayerId == User.GetPlayerId();
        }

        //-----the admin looks after the game's rooms, players only their own
        private bool CanChange(Room room)
        {
            return room.PlayerId == null ? User.IsAdmin() : room.PlayerId == User.GetPlayerId();
        }
    }
}