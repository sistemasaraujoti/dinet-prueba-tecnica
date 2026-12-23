using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Dinet.Application.Exceptions;
using Dinet.Application.Queries;
using Dinet.Application.Results;
using Dinet.Domain;
using Dinet.Domain.Entities;
using Dinet.Infrastructure.Data;
using Microsoft.Data.SqlClient;

namespace Dinet.Infrastructure.Repositories
{
    public class MovimientoRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public MovimientoRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<ResultadoPaginado<MovimientoInventario>> ConsultarAsync(ConsultarMovimientosQuery query)
        {
            using IDbConnection connection = _connectionFactory.CrearConexion();

            var filas = (await connection.QueryAsync<MovimientoInventarioConTotal>(
                "usp_dnt_MovimientoInventario_Consultar",
                new
                {
                    query.FechaDesde,
                    query.FechaHasta,
                    query.TipoMovimiento,
                    query.NroDocumento,
                    query.PageNumber,
                    query.PageSize
                },
                commandType: CommandType.StoredProcedure)).ToList();

            return new ResultadoPaginado<MovimientoInventario>
            {
                Items = filas.Cast<MovimientoInventario>().ToList(),
                TotalRegistros = filas.Count > 0 ? filas[0].TotalRegistros : 0
            };
        }

        public Task InsertarAsync(MovimientoInventario movimiento) =>
            EjecutarAsync("usp_dnt_MovimientoInventario_Insertar", ParametrosDeMovimiento(movimiento));

        public Task ActualizarAsync(MovimientoInventario movimiento) =>
            EjecutarAsync("usp_dnt_MovimientoInventario_Actualizar", ParametrosDeMovimiento(movimiento));

        public Task EliminarAsync(MovimientoKey key) =>
            EjecutarAsync("usp_dnt_MovimientoInventario_Eliminar", new
            {
                key.CodCia,
                key.CompaniaVenta3,
                key.AlmacenVenta,
                key.TipoMovimiento,
                key.TipoDocumento,
                key.NroDocumento,
                key.CodItem
            });

        /// <summary>SQL Server le pone el número 50000 a cualquier RAISERROR sin número registrado
        /// con sp_addmessage; es justo el que usan nuestros SP para señalar una regla de negocio
        /// (stock insuficiente, movimiento inexistente, validaciones). Se traduce aquí, antes de
        /// que la excepción cruda de ADO.NET suba hasta el controller.</summary>
        private const int RaiserrorSinNumeroRegistrado = 50000;

        /// <summary>Número nativo de SQL Server para "violación de PRIMARY KEY" (clave duplicada).</summary>
        private const int ClaveDuplicada = 2627;

        private async Task EjecutarAsync(string storedProcedure, object parametros)
        {
            using IDbConnection connection = _connectionFactory.CrearConexion();
            try
            {
                await connection.ExecuteAsync(storedProcedure, parametros, commandType: CommandType.StoredProcedure);
            }
            catch (SqlException ex) when (ex.Number == RaiserrorSinNumeroRegistrado)
            {
                throw new ReglaDeNegocioException(ex.Message, ex);
            }
            catch (SqlException ex) when (ex.Number == ClaveDuplicada)
            {
                throw new ReglaDeNegocioException("Ya existe un movimiento con esa clave.", ex);
            }
        }

        private static object ParametrosDeMovimiento(MovimientoInventario m) => new
        {
            m.CodCia,
            m.CompaniaVenta3,
            m.AlmacenVenta,
            m.TipoMovimiento,
            m.TipoDocumento,
            m.NroDocumento,
            m.CodItem,
            m.Proveedor,
            m.AlmacenDestino,
            m.Cantidad,
            m.DocRef1,
            m.DocRef2,
            m.DocRef3,
            m.DocRef4,
            m.DocRef5,
            m.FechaTransaccion
        };

        /// <summary>
        /// usp_dnt_MovimientoInventario_Consultar ya alias sus columnas a estos mismos nombres,
        /// así que Dapper mapea directo; esta subclase solo agrega el total de registros de la página.
        /// </summary>
        private class MovimientoInventarioConTotal : MovimientoInventario
        {
            public int TotalRegistros { get; set; }
        }
    }
}
