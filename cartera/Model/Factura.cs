using System.ComponentModel.DataAnnotations;

namespace cartera.Model
{
    public class Factura
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClienteId { get; set; }

        [Required]
        public int NumeroFactura { get; set; }

        [Required]
        public DateOnly emision { get; set; }

        [Required]
        public DateOnly vencimiento { get; set; } = new DateOnly();

        [Required]
        public decimal Importe { get; set; }
    }
}
