namespace Dinet.Domain
{
    /// <summary>Identifica un movimiento por su clave primaria completa (7 columnas de MOV_INVENTARIO).</summary>
    public class MovimientoKey
    {
        public string CodCia { get; set; }
        public string CompaniaVenta3 { get; set; }
        public string AlmacenVenta { get; set; }
        public string TipoMovimiento { get; set; }
        public string TipoDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string CodItem { get; set; }
    }
}
