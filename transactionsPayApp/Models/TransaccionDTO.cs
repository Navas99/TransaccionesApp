namespace transactionsPayApp.Models
{
    public class TransaccionDTO
    {
        public decimal Monto { get; set; }
        public string TipoTransaccion { get; set; }
        public string CuentaDestino { get; set; }
        public string DetallesAdicionales { get; set; }
    }
}
