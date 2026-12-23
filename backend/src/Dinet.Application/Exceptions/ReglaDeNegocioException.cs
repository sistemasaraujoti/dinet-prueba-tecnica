using System;

namespace Dinet.Application.Exceptions
{
    /// <summary>
    /// Representa una violación de una regla de negocio levantada por un stored procedure (RAISERROR),
    /// por ejemplo "Stock insuficiente" o "El movimiento indicado no existe".
    /// </summary>
    public class ReglaDeNegocioException : Exception
    {
        public ReglaDeNegocioException(string message) : base(message) { }
        public ReglaDeNegocioException(string message, Exception innerException) : base(message, innerException) { }
    }
}
