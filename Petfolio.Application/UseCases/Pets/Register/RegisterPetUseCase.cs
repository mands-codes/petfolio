using Petfolio.Comunication.Requests;
using Petfolio.Comunication.Responses;

namespace Petfolio.Application.UseCases.Pets.Register
{
    public class RegisterPetUseCase
    {
        public ResponseRegisterPetJson Register(RequestPetRegisterJson request)
        {
            return new ResponseRegisterPetJson { Id = 1, Name = "Palmito" };
        }
    }
}
