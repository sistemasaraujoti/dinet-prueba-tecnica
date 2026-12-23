using System;

namespace Dinet.Domain.Entities
{
    public class StockAlmacenItem
    {
        public string CodCia { get; set; }
        public string Almacen { get; set; }
        public string CodItem { get; set; }
        public int CantidadDisponible { get; set; }
        public DateTime FechaActualizacion { get; set; }
    }
}
