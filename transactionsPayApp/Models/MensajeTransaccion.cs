namespace transactionsPayApp.Models
{
    public class MensajeTransaccion
    {
        public int TransaccionId { get; set; }
        public decimal Monto { get; set; }
        public TipoTransaccion TipoTransaccion { get; set; }
        public string CuentaDestino { get; set; }
    }
}
