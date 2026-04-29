using Apichka.Models;

namespace Apichka.Dtos
{
    public class ClientDto
    {
        public int Idclient { get; set; }

        public string Firstname { get; set; } = null!;

        public string Lastname { get; set; } = null!;

        public string Patronomyc { get; set; } = null!;

        public int IdGender { get; set; }

        public string Namegender { get; set; } = null!;
    }
}
