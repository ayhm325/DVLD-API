using Application.Common.Results;
using Application.DTOs.UserDTO;
using Application.Interfaces;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DVLD.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // =========================
        // GET ALL
        // GET: api/Users
        // =========================
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _userService.GetAllUsersAsync();

            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }


        // =========================
        // GET BY ID
        // GET: api/Users/{id}
        // =========================
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _userService.GetUserByIdAsync(id);
            if (result.IsFailure)
                return HandleFailure(result);
            return Ok(result.Value);
        }

        // =========================
        // GET BY PersonID
        // GET: api/Users/person/{personId}
        // =========================
        [HttpGet("person/{personId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByPersonId(int personId)
        {
            var result = await _userService.GetUserByPersonIdAsync(personId);
            if (result.IsFailure)
                return HandleFailure(result);
            return Ok(result.Value);
        }

        // =========================
        // GET BY USERNAME
        // GET: api/Users/user/{userName}
        // =========================
        [HttpGet("user/{userName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByUserName(string userName)
        {
            var result = await _userService.GetUserByUsernameAsync(userName);
            if (result.IsFailure)
                return HandleFailure(result);
            return Ok(result.Value);
        }


        // =========================
        // CREATE
        // POST: api/Users
        // =========================
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            var result = await _userService.AddUserAsync(dto);

            if(result.IsFailure)
                return HandleFailure(result);

            return CreatedAtAction(
                
                nameof(GetById),
                new { id = result.Value },
                new {userId = result.Value});
        }

        // =========================
        // UPDATE
        // PUT: api/Users/{id}
        // =========================
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(
            int id, [FromBody] UpdateUserDto dto)
        {
            var result = await _userService.UpdateUserAsync(id, dto);
            if (result.IsFailure)
                return HandleFailure(result);
            
            return NoContent();
        }

        // =========================
        // DELETE
        // DELETE: api/Users/{id}
        // =========================
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteUserAsync(id);

            if (result.IsFailure)
                return HandleFailure(result);

            return NoContent();
        }

        // =========================
        // CHANGE PASSWORD
        // PUT: api/Users/{id}/password
        // =========================
        [HttpPut("{id:int}/password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> ChangePassword(
            int id,
            [FromBody] ChangePasswordDto dto)
        {
            var result =
                await _userService.ChangePasswordAsync(id, dto);

            if (result.IsFailure)
                return HandleFailure(result);

            return NoContent();
        }


        // =========================
        // HANDLE ERRORS
        // =========================
        private IActionResult HandleFailure(Result result)
        {
            return result.ErrorType switch
            {
                ErrorType.Validation =>
                    Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Validation Error",
                        detail: result.Error
                    ),

                ErrorType.NotFound =>
                    Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Not Found",
                        detail: result.Error
                    ),

                ErrorType.Conflict =>
                    Problem(
                        statusCode: StatusCodes.Status409Conflict,
                        title: "Conflict",
                        detail: result.Error
                    ),

                _ =>
                    Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Internal Server Error",
                        detail: result.Error
                    ),

            };
        }

    }
}
