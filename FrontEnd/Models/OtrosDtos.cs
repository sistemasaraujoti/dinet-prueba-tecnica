using System;
using System.Collections.Generic;

namespace Dinet.Client.WinForms.Models
{
    public class ConsultaMovimientosResultadoDto
    {
        public List<MovimientoDto> Items { get; set; }
        public int TotalRegistros { get; set; }
    }

    public class StockDto
    {
        public string CodCia { get; set; }
        public string Almacen { get; set; }
        public string CodItem { get; set; }
        public int CantidadDisponible { get; set; }
        public DateTime FechaActualizacion { get; set; }
    }

    public class CatalogoItemDto
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        public override string ToString() => $"{Codigo} - {Descripcion}";
    }
}
