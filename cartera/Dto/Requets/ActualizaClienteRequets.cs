using System.ComponentModel.DataAnnotations;

namespace cartera.Dto.Requets
{
    public class ActualizaClienteRequets
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public int Identificacion { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
    }
}
