using System;

namespace Dinet.Application.Queries
{
    public class ConsultarMovimientosQuery
    {
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public string TipoMovimiento { get; set; }
        public string NroDocumento { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}
