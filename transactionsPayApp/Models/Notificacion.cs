using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace transactionsPayApp.Models
{
    public enum EstadoNotificacion {
        Enviado,
        Fallido
    }
    public class Notificacion
    {
        public int NotificacionId { get; set; }

        [Required]
        public int TransaccionId { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "El email no es válido")]
        public string EmailCliente { get; set; }

        [Required]
        public EstadoNotificacion EstadoNotificacion { get; set; }

        [Required]
        public DateTime FechaEnvio { get; set; }

        

        public Transaccion Transaccion { get; set; }
    }
}
