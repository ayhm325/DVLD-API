using Application.Common.Results;
using Application.DTOs.PersonDTO;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DVLD.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private readonly IPersonService _personService;

        public PeopleController(IPersonService personService)
        {
            _personService = personService;
        }

        // =========================
        // GET ALL
        // GET: api/People
        // =========================

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _personService.GetAllPeopleAsync();

            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }

        // =========================
        // GET BY ID
        // GET: api/People/{id}
        // =========================

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var result =
                await _personService.GetPersonByIdAsync(id);

            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }

        // =========================
        // GET BY NATIONAL NUMBER
        // GET: api/People/national/{nationalNo}
        // =========================

        [HttpGet("national/{nationalNo}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByNationalNo(string nationalNo)
        {
            var result =
                await _personService
                    .GetPersonByNationalNoAsync(nationalNo);

            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }

        // =========================
        // CREATE
        // POST: api/People
        // =========================

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(
            [FromBody] PersonCreateUpdateDto dto)
        {
            var result =
                await _personService.AddPersonAsync(dto);

            if (result.IsFailure)
                return HandleFailure(result);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Value },
                new { personId = result.Value });
        }

        // =========================
        // UPDATE
        // PUT: api/People/{id}
        // =========================

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(
            int id,[FromBody] PersonCreateUpdateDto dto)
        {
            var result = await _personService.UpdatePersonAsync(id, dto);

            if (result.IsFailure)
                return HandleFailure(result);

            return NoContent();
        }

        // =========================
        // DELETE
        // DELETE: api/People/{id}
        // =========================

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _personService.DeletePersonAsync(id);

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
                        detail: result.Error),

                ErrorType.NotFound =>
                    Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Not Found",
                        detail: result.Error),

                ErrorType.Conflict =>
                    Problem(
                        statusCode: StatusCodes.Status409Conflict,
                        title: "Conflict",
                        detail: result.Error),

                ErrorType.Failure =>
                    Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Internal Server Error",
                        detail: result.Error),

                _ =>
                    Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Internal Server Error",
                        detail: "An unexpected error occurred.")
            };
        }

    }
}