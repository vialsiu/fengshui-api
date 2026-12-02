//----players sign up and log in here, both hand back an api key
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
    /// signing up, logging in and your own player details
    /// </summary>
    /// <param name="players">where players are stored</param>
    /// <param name="hasher">hashes and checks passwords</param>
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController(IPlayerRepository players, IPasswordHasher<Player> hasher) : ControllerBase
    {
        /// <summary>
        /// sign up as a new player and get an api key back
        /// </summary>
        /// <param name="player">your name, email and password</param>
        /// <returns>the new player with their api key</returns>
        /// <response code="201">player made, the api key comes back with it</response>
        /// <response code="400">the name, email or password isn't valid</response>
        /// <response code="409">that email already has an account</response>
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<PlayerDTO>> PostPlayer(PlayerCreateDTO player)
        {
            var error = PlayerValidator.Validate(player);
            if (error != null)
                return BadRequest(error);

            //---emails are stored lowercase so Sofia@x.ie and sofia@x.ie are the same account
            var email = player.Email!.Trim().ToLowerInvariant();
            if (await players.GetByEmailAsync(email) != null)
                return Conflict("that email is already registered");

            var made = new Player
            {
                Name = player.Name!.Trim(),
                Email = email,
                ApiKey = ApiKeyGenerator.NewKey()
            };
            //------the hasher salts and hashes the password, only the hash is saved
            //--ref https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.identity.passwordhasher-1
            made.PasswordHash = hasher.HashPassword(made, player.Password!);

            var saved = await players.AddAsync(made);
            return CreatedAtAction(nameof(GetPlayer), new { id = saved.Id }, saved.ToDto(withKey: true));
        }

        /// <summary>
        /// log in with your email and password and get a fresh api key
        /// </summary>
        /// <param name="login">your email and password</param>
        /// <returns>you, with a new api key</returns>
        /// <response code="200">logged in, the old key stops working</response>
        /// <response code="401">wrong email or password</response>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<PlayerDTO>> Login(PlayerLoginDTO login)
        {
            //--------the same message for a wrong email and a wrong password, so nobody can find out which emails exist
            const string wrong = "wrong email or password";

            if (string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrEmpty(login.Password))
                return Unauthorized(wrong);

            var player = await players.GetByEmailAsync(login.Email.Trim().ToLowerInvariant());
            if (player?.PasswordHash == null)
                return Unauthorized(wrong);

            var result = hasher.VerifyHashedPassword(player, player.PasswordHash, login.Password);
            if (result == PasswordVerificationResult.Failed)
                return Unauthorized(wrong);

            //---a new key on every login, so an old key someone copied stops working
            player.ApiKey = ApiKeyGenerator.NewKey();
            if (result == PasswordVerificationResult.SuccessRehashNeeded)
                player.PasswordHash = hasher.HashPassword(player, login.Password);
            await players.UpdateAsync(player);

            return player.ToDto(withKey: true);
        }

        /// <summary>
        /// get your own player details
        /// </summary>
        /// <param name="id">player id</param>
        /// <returns>the player, without the api key</returns>
        /// <response code="200">found it</response>
        /// <response code="401">no api key sent</response>
        /// <response code="403">that's someone else's player</response>
        /// <response code="404">no player with that id</response>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<PlayerDTO>> GetPlayer(int id)
        {
            //-------players can only see themselves, the admin can see anyone
            if (!User.IsAdmin() && User.GetPlayerId() != id)
                return Forbid();

            var player = await players.GetByIdAsync(id);
            if (player == null)
                return NotFound();

            return player.ToDto();
        }
    }
}
