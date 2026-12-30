using System.ComponentModel.DataAnnotations;

namespace cartera.Dto.Requets
{
    public class ClienteRequets
    {
        [Required(ErrorMessage ="La identificación es requerida")]
        [StringLength(10)]
        public int Identificacion { get; set; }

        [Required(ErrorMessage ="El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage ="El email es requerido")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
    }
}
