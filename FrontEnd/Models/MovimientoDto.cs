using System;

namespace Dinet.Client.WinForms.Models
{
    /// <summary>
    /// Espejo del movimiento tal como lo expone la API. Vive aparte del Domain de .NET 8
    /// porque un proyecto en .NET Framework 4.8 no puede referenciar una librería net8.0;
    /// la única conexión entre ambos es HTTP + JSON.
    /// </summary>
    public class MovimientoDto
    {
        public string CodCia { get; set; }
        public string CompaniaVenta3 { get; set; }
        public string AlmacenVenta { get; set; }
        public string TipoMovimiento { get; set; }
        public string TipoDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string CodItem { get; set; }
        public string Proveedor { get; set; }
        public string AlmacenDestino { get; set; }
        public int Cantidad { get; set; }
        public string DocRef1 { get; set; }
        public string DocRef2 { get; set; }
        public string DocRef3 { get; set; }
        public string DocRef4 { get; set; }
        public string DocRef5 { get; set; }
        public DateTime FechaTransaccion { get; set; }
    }

    public class MovimientoKeyDto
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
