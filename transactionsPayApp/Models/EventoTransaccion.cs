using System.ComponentModel.DataAnnotations;

namespace transactionsPayApp.Models
{
    public class EventoTransaccion
    {
        public int EventoTransaccionId { get; set; }

        [Required]
        public int TransaccionId { get; set; }
        [Required]
        [StringLength(100)]
        public string TipoEvento { get; set; }
        [StringLength(300)]
        public string Descripcion { get; set; }
        [Required]
        public DateTime FechaEvento { get; set; }
        
        public Transaccion? Transaccion { get; set; }
    }
}
