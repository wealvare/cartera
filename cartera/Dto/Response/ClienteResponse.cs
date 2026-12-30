using System.ComponentModel.DataAnnotations;

namespace cartera.Dto.Response
{
    public class ClienteResponse
    {
        public int Id { get; set; }

        public int Identificacion { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
