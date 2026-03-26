namespace transactionsPayApp.Models
{
    public class ColaTransaccionPendientes
    {
        public int TransaccionId { get; set; }

        public decimal Monto { get; set; }

        public TipoTransaccion TipoTransaccion { get; set; }

        public EstadoTransaccion Estado { get; set; }
    }
}
