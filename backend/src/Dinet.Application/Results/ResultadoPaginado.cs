using System.Collections.Generic;

namespace Dinet.Application.Results
{
    public class ResultadoPaginado<T>
    {
        public IReadOnlyList<T> Items { get; set; }
        public int TotalRegistros { get; set; }
    }
}
