//-----saving, checking and reporting on layouts, the heart of the game
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FengShui.Api.Auth;
using FengShui.Api.DTOs;
using FengShui.Api.Mapping;
using FengShui.Api.Models;
using FengShui.Api.Repositories;
using FengShui.Api.RulesEngine;
using FengShui.Api.Services;

namespace FengShui.Api.Controllers
{
    /// <summary>
    /// saving, checking, qi flow and reports for layouts
    /// </summary>
    /// <param name="layouts">where layouts are stored</param>
    /// <param name="placementService">checks and builds the pieces</param>
    /// <param name="checker">the rules engine</param>
    /// <param name="reporter">builds the consultation reports</param>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LayoutController(
        ILayoutRepository layouts,
        IPlacementService placementService,
        ILayoutChecker checker,
        IConsultationReporter reporter) : ControllerBase
    {
        //----names longer than this won't fit in the saved layouts list
        private const int MaxNameLength = 40;

        /// <summary>
        /// see every layout you've saved
        /// </summary>
        /// <returns>your layouts, newest first</returns>
        /// <response code="200">the list, can be empty</response>
        /// <response code="401">no api key sent</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LayoutDTO>>> GetLayouts()
        {
            //---the admin doesn't save layouts, so they just get an empty list
            var playerId = User.GetPlayerId();
            if (playerId == null)
                return new List<LayoutDTO>();

            var mine = await layouts.GetForPlayerAsync(playerId.Value);
            return mine.Select(l => l.ToDto()).ToList();
        }

        /// <summary>
        /// see one layout, your own or one of the game's starting layouts
        /// </summary>
        /// <param name="id">layout id</param>
        /// <returns>the layout with every piece</returns>
        /// <response code="200">found it</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">it's someone else's layout</response>
        /// <response code="404">no layout with that id</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<LayoutDTO>> GetLayout(int id)
        {
            var found = await layouts.GetWithPlacementsAsync(id);
            if (found == null)
                return NotFound();

            if (!CanSee(found))
                return Forbid();

            return found.ToDto();
        }

        /// <summary>
        /// save a new layout for a request or your own room
        /// </summary>
        /// <param name="layout">the room, the request if there is one, and every piece</param>
        /// <returns>the saved layout</returns>
        /// <response code="201">saved against your player</response>
        /// <response code="400">no name, two pieces overlap, a piece is outside the room, a furniture code doesn't exist, or there's more of a piece than the client owns</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">the admin key can't save layouts, only players can</response>
        /// <response code="404">the room or request doesn't exist</response>
        [HttpPost]
        [Authorize(Roles = ApiKeyDefaults.PlayerRole)]
        public async Task<ActionResult<LayoutDTO>> PostLayout(LayoutCreateDTO layout)
        {
            var nameError = CheckName(layout.Name);
            if (nameError != null)
                return BadRequest(nameError);

            var playerId = User.GetPlayerId();
            var built = await placementService.BuildAsync(layout.RoomId, layout.RequestId, layout.Placements, playerId, false);
            if (!built.Ok)
                return built.NotFound ? NotFound(built.Error) : BadRequest(built.Error);

            var made = new Layout
            {
                Kind = LayoutKind.Player,
                Name = layout.Name!.Trim(),
                RoomId = layout.RoomId,
                RequestId = layout.RequestId,
                PlayerId = playerId,
                UpdatedAt = DateTime.UtcNow,
                Placements = built.Placements
            };
            await layouts.AddAsync(made);

            return CreatedAtAction(nameof(GetLayout), new { id = made.Id }, made.ToDto());
        }

        /// <summary>
        /// change one of your saved layouts
        /// </summary>
        /// <param name="id">layout id</param>
        /// <param name="layout">the new name and pieces</param>
        /// <response code="204">changed</response>
        /// <response code="400">no name, two pieces overlap, a piece is outside the room, a furniture code doesn't exist, or there's more of a piece than the client owns</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">it's someone else's layout, or one of the game's</response>
        /// <response code="404">no layout with that id</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLayout(int id, LayoutUpdateDTO layout)
        {
            var nameError = CheckName(layout.Name);
            if (nameError != null)
                return BadRequest(nameError);

            //---plain load, the pieces get replaced so the old ones shouldn't be tracked
            var existing = await layouts.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            var playerId = User.GetPlayerId();
            if (existing.PlayerId == null || existing.PlayerId != playerId)
                return Forbid();

            //------the room and request stay the same, only the pieces and name change
            var built = await placementService.BuildAsync(existing.RoomId, existing.RequestId, layout.Placements, playerId, false);
            if (!built.Ok)
                return BadRequest(built.Error);

            existing.Name = layout.Name!.Trim();
            existing.UpdatedAt = DateTime.UtcNow;
            await layouts.ReplacePlacementsAsync(existing, built.Placements);

            return NoContent();
        }

        /// <summary>
        /// delete one of your saved layouts
        /// </summary>
        /// <param name="id">layout id</param>
        /// <response code="204">deleted</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">it's someone else's layout, or one of the game's</response>
        /// <response code="404">no layout with that id</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLayout(int id)
        {
            var existing = await layouts.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            if (existing.PlayerId == null || existing.PlayerId != User.GetPlayerId())
                return Forbid();

            //--------the pieces cascade with the layout
            await layouts.DeleteAsync(existing);
            return NoContent();
        }

        /// <summary>
        /// check a layout against the feng shui rules without saving it
        /// </summary>
        /// <param name="layout">the room, the request if there is one, and every piece</param>
        /// <returns>broken rules (heaviest first), kept rules and a harmony score</returns>
        /// <response code="200">checked, harmony is 100 when every rule is followed</response>
        /// <response code="400">two pieces overlap, a piece is outside the room, a furniture code doesn't exist, or there's more of a piece than the client owns</response>
        /// <response code="401">no api key sent</response>
        /// <response code="404">the room or request doesn't exist</response>
        [HttpPost("check")]
        public async Task<ActionResult<CheckResultDTO>> CheckLayout(LayoutCheckDTO layout)
        {
            //---same checks as saving first, the rules only make sense for a layout that's actually possible
            var built = await placementService.BuildAsync(layout.RoomId, layout.RequestId, layout.Placements,
                User.GetPlayerId(), User.IsAdmin());
            if (!built.Ok)
                return built.NotFound ? NotFound(built.Error) : BadRequest(built.Error);

            var result = await checker.CheckAsync(built.Room!, built.Placements, built.Request);
            return result.ToDto();
        }

        /// <summary>
        /// find how qi flows through a layout, from the door to the window
        /// </summary>
        /// <param name="layout">the room, the request if there is one, and every piece</param>
        /// <returns>the shortest path qi takes to the window and any squares it never reaches</returns>
        /// <response code="200">worked out, an empty room has no stuck squares</response>
        /// <response code="400">two pieces overlap, a piece is outside the room, a furniture code doesn't exist, or there's more of a piece than the client owns</response>
        /// <response code="401">no api key sent</response>
        /// <response code="404">the room or request doesn't exist</response>
        [HttpPost("qiflow")]
        public async Task<ActionResult<QiFlowDTO>> GetQiFlow(LayoutCheckDTO layout)
        {
            //---same checks as saving, so qi flow is never worked out for an impossible layout
            var built = await placementService.BuildAsync(layout.RoomId, layout.RequestId, layout.Placements,
                User.GetPlayerId(), User.IsAdmin());
            if (!built.Ok)
                return built.NotFound ? NotFound(built.Error) : BadRequest(built.Error);

            return QiFlow.Trace(built.Room!, built.Placements).ToDto();
        }

        /// <summary>
        /// get the consultation report for one of your saved layouts, the before and after for the client
        /// </summary>
        /// <param name="id">layout id</param>
        /// <returns>the client and request, the harmony before and after, what got fixed and what's still broken</returns>
        /// <response code="200">the report, works without a request for your own room too</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">it's someone else's layout</response>
        /// <response code="404">no layout with that id</response>
        [HttpGet("{id}/report")]
        public async Task<ActionResult<ReportDTO>> GetReport(int id)
        {
            var found = await layouts.GetWithPlacementsAsync(id);
            if (found == null)
                return NotFound();

            if (!CanSee(found))
                return Forbid();

            //------the reporter pulls in the request, the messy start and the rules engine
            var report = await reporter.BuildAsync(found);
            return report.ToDto();
        }

        //-----start and example layouts belong to the game, everyone can see them, saved ones only their owner and the admin
        private bool CanSee(Layout layout)
        {
            return layout.PlayerId == null || User.IsAdmin() || layout.PlayerId == User.GetPlayerId();
        }

        //---every saved layout needs a name so it shows up nicely in your list
        private static string? CheckName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "the layout needs a name";
            if (name.Trim().Length > MaxNameLength)
                return $"the name can be at most {MaxNameLength} characters";
            return null;
        }
    }
}