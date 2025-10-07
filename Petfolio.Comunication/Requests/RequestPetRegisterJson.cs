using Petfolio.Comunication.Enums;

namespace Petfolio.Comunication.Requests
{
    public class RequestPetRegisterJson
    {
        public string Name { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public PetType Type { get; set; }
    }
}
