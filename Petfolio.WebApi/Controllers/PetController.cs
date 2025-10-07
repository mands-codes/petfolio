using Microsoft.AspNetCore.Mvc;
using Petfolio.Application.UseCases.Pets.Register;
using Petfolio.Comunication.Requests;
using Petfolio.Comunication.Responses;

namespace Petfolio.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PetController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof (ResponseRegisterPetJson), StatusCodes.Status201Created)]
        public IActionResult Register([FromBody] RequestPetRegisterJson request)
        {
            var response = new RegisterPetUseCase().Register(request);

            return Created(string.Empty, response);
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult Update([FromRoute] int id)
        {
            return NoContent();
        }
    }
}
