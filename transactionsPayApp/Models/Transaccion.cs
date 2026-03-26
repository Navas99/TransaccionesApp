using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace transactionsPayApp.Models
{
    public enum TipoTransaccion
    {
        PagoConTarjeta,
        TransferenciaBancaria
    }

    public enum EstadoTransaccion
    {
        Pendiente,
        Exitosa,
        Fallida
    }
    public class Transaccion
    {
        public int TransaccionId { get; set; }
        
        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(0.50, double.MaxValue, ErrorMessage = "El monto mínimo es 0.50")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Monto { get; set; }
        
        [Required(ErrorMessage = "El tipo de transaccion es obligatoria")]
        public TipoTransaccion TipoTransaccion { get; set; }

        [Required(ErrorMessage = "La cuenta de destino es obligatoria")]
        public string CuentaDestino { get; set; }

        [StringLength(200)]
        public string? DetallesAdicionales { get; set; }

        
        public EstadoTransaccion Estado { get; set; } = EstadoTransaccion.Pendiente;

        
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaProcesamiento { get; set; }
        public DateTime? FechaNotificacion { get; set; }

        public ICollection<EventoTransaccion>? Eventos { get; set; }

        public Notificacion? Notificacion { get; set; }

    }
}
