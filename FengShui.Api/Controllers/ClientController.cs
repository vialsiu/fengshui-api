//------the clients behind the requests, players read them, the admin manages them
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FengShui.Api.Auth;
using FengShui.Api.DTOs;
using FengShui.Api.Mapping;
using FengShui.Api.Models;
using FengShui.Api.Repositories;
using FengShui.Api.Validation;

namespace FengShui.Api.Controllers
{
    /// <summary>
    /// the clients, the people who send in requests
    /// </summary>
    /// <param name="clients">where clients are stored</param>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientController(IClientRepository clients) : ControllerBase
    {
        /// <summary>
        /// see every client and how many rooms they want fixed
        /// </summary>
        /// <returns>all the client cards</returns>
        /// <response code="200">the list, can be empty</response>
        /// <response code="401">no api key sent</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDTO>>> GetClients()
        {
            var all = await clients.GetAllWithRequestsAsync();
            return all.Select(c => c.ToDto()).ToList();
        }

        /// <summary>
        /// see one client
        /// </summary>
        /// <param name="id">client id</param>
        /// <returns>the client card</returns>
        /// <response code="200">found them</response>
        /// <response code="401">no api key sent</response>
        /// <response code="404">no client with that id</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDTO>> GetClient(int id)
        {
            var found = await clients.GetWithRequestsAsync(id);
            if (found == null)
                return NotFound();

            return found.ToDto();
        }

        /// <summary>
        /// add a client (admin only)
        /// </summary>
        /// <param name="client">the new client</param>
        /// <returns>the client that was made</returns>
        /// <response code="201">client made</response>
        /// <response code="400">missing name, the age doesn't match the birth year, or the kua formula isn't valid</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">not the admin key</response>
        [HttpPost]
        [Authorize(Roles = ApiKeyDefaults.AdminRole)]
        public async Task<ActionResult<ClientDTO>> PostClient(ClientCreateDTO client)
        {
            var error = ClientValidator.Validate(client);
            if (error != null)
                return BadRequest(error);

            var made = new Client();
            client.CopyTo(made);
            await clients.AddAsync(made);

            //---a brand new client has no requests yet, so the card shows 0
            return CreatedAtAction(nameof(GetClient), new { id = made.Id }, made.ToDto());
        }

        /// <summary>
        /// change a client (admin only)
        /// </summary>
        /// <param name="id">client id</param>
        /// <param name="client">the new details</param>
        /// <response code="204">changed</response>
        /// <response code="400">missing name, the age doesn't match the birth year, or the kua formula isn't valid</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">not the admin key</response>
        /// <response code="404">no client with that id</response>
        [HttpPut("{id}")]
        [Authorize(Roles = ApiKeyDefaults.AdminRole)]
        public async Task<IActionResult> PutClient(int id, ClientCreateDTO client)
        {
            var error = ClientValidator.Validate(client);
            if (error != null)
                return BadRequest(error);

            var existing = await clients.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            client.CopyTo(existing);
            await clients.UpdateAsync(existing);

            return NoContent();
        }

        /// <summary>
        /// remove a client and their requests (admin only)
        /// </summary>
        /// <param name="id">client id</param>
        /// <response code="204">removed, with their requests, inventories and layouts</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">not the admin key</response>
        /// <response code="404">no client with that id</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = ApiKeyDefaults.AdminRole)]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var existing = await clients.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await clients.DeleteWithRequestsAsync(existing);
            return NoContent();
        }
    }
}
