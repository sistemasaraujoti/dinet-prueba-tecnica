using System;
using System.Linq;
using System.Windows.Forms;
using Dinet.Client.WinForms.Models;
using Dinet.Client.WinForms.Services;

namespace Dinet.Client.WinForms
{
    public partial class MovimientoEditForm : Form
    {
        private readonly DinetApiClient _api;
        private readonly MovimientoDto _original;
        private readonly bool _esEdicion;

        public MovimientoEditForm(DinetApiClient api, MovimientoDto movimientoAEditar)
        {
            InitializeComponent();
            _api = api;
            _original = movimientoAEditar;
            _esEdicion = movimientoAEditar != null;
            Load += MovimientoEditForm_Load;
        }

        private async void MovimientoEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                var tiposMovimiento = await _api.ListarTiposMovimientoAsync();
                var tiposDocumento = await _api.ListarTiposDocumentoAsync();

                cmbTipoMovimiento.Items.Clear();
                foreach (var t in tiposMovimiento) cmbTipoMovimiento.Items.Add(t);

                cmbTipoDocumento.Items.Clear();
                foreach (var t in tiposDocumento) cmbTipoDocumento.Items.Add(t);

                if (_esEdicion) CargarDatosExistentes();
                else CargarValoresPorDefecto();

                ActualizarDisponibilidadAlmacenDestino();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private void CargarDatosExistentes()
        {
            Text = "Corregir movimiento";

            txtCodCia.Text = _original.CodCia;
            txtCompaniaVenta3.Text = _original.CompaniaVenta3;
            txtAlmacenVenta.Text = _original.AlmacenVenta;
            txtNroDocumento.Text = _original.NroDocumento;
            txtCodItem.Text = _original.CodItem;
            txtProveedor.Text = _original.Proveedor;
            txtAlmacenDestino.Text = _original.AlmacenDestino;
            numCantidad.Value = _original.Cantidad;
            dtpFechaTransaccion.Value = _original.FechaTransaccion;

            SeleccionarPorCodigo(cmbTipoMovimiento, _original.TipoMovimiento);
            SeleccionarPorCodigo(cmbTipoDocumento, _original.TipoDocumento);

            // La identidad del movimiento (clave primaria) no se puede cambiar al corregir.
            txtCodCia.Enabled = false;
            txtCompaniaVenta3.Enabled = false;
            txtAlmacenVenta.Enabled = false;
            txtNroDocumento.Enabled = false;
            txtCodItem.Enabled = false;
            cmbTipoMovimiento.Enabled = false;
            cmbTipoDocumento.Enabled = false;
        }

        private void CargarValoresPorDefecto()
        {
            Text = "Registrar movimiento";
            dtpFechaTransaccion.Value = DateTime.Today;
            numCantidad.Value = 1;
            if (cmbTipoMovimiento.Items.Count > 0) cmbTipoMovimiento.SelectedIndex = 0;
            if (cmbTipoDocumento.Items.Count > 0) cmbTipoDocumento.SelectedIndex = 0;
        }

        private static void SeleccionarPorCodigo(ComboBox combo, string codigo)
        {
            foreach (var item in combo.Items.Cast<CatalogoItemDto>())
            {
                if (item.Codigo == codigo) { combo.SelectedItem = item; return; }
            }
        }

        private void cmbTipoMovimiento_SelectedIndexChanged(object sender, EventArgs e)
            => ActualizarDisponibilidadAlmacenDestino();

        private void ActualizarDisponibilidadAlmacenDestino()
        {
            var tipo = cmbTipoMovimiento.SelectedItem as CatalogoItemDto;
            var esTransferencia = tipo?.Codigo == Dinet.Client.WinForms.Constantes.TipoMovimiento.Transferencia;
            txtAlmacenDestino.Enabled = esTransferencia;
            if (!esTransferencia) txtAlmacenDestino.Text = string.Empty;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            var tipoMovimiento = cmbTipoMovimiento.SelectedItem as CatalogoItemDto;
            var tipoDocumento = cmbTipoDocumento.SelectedItem as CatalogoItemDto;

            if (string.IsNullOrWhiteSpace(txtCodCia.Text) || string.IsNullOrWhiteSpace(txtCompaniaVenta3.Text) ||
                string.IsNullOrWhiteSpace(txtAlmacenVenta.Text) || tipoMovimiento == null || tipoDocumento == null ||
                string.IsNullOrWhiteSpace(txtNroDocumento.Text) || string.IsNullOrWhiteSpace(txtCodItem.Text))
            {
                lblError.Text = "Cod. Cía, Compañía venta, Almacén venta, Tipo movimiento, Tipo documento, " +
                    "Nro. documento y Cod. Item son obligatorios (forman la clave primaria).";
                return;
            }

            if (numCantidad.Value <= 0)
            {
                lblError.Text = "La cantidad debe ser mayor a cero.";
                return;
            }

            var esTransferencia = tipoMovimiento.Codigo == Dinet.Client.WinForms.Constantes.TipoMovimiento.Transferencia;
            if (esTransferencia && string.IsNullOrWhiteSpace(txtAlmacenDestino.Text))
            {
                lblError.Text = "El almacén destino es obligatorio para una transferencia.";
                return;
            }

            var movimiento = new MovimientoDto
            {
                CodCia = txtCodCia.Text.Trim(),
                CompaniaVenta3 = txtCompaniaVenta3.Text.Trim(),
                AlmacenVenta = txtAlmacenVenta.Text.Trim(),
                TipoMovimiento = tipoMovimiento.Codigo,
                TipoDocumento = tipoDocumento.Codigo,
                NroDocumento = txtNroDocumento.Text.Trim(),
                CodItem = txtCodItem.Text.Trim(),
                Proveedor = string.IsNullOrWhiteSpace(txtProveedor.Text) ? null : txtProveedor.Text.Trim(),
                AlmacenDestino = esTransferencia ? txtAlmacenDestino.Text.Trim() : null,
                Cantidad = (int)numCantidad.Value,
                FechaTransaccion = dtpFechaTransaccion.Value.Date,
                DocRef1 = _original?.DocRef1
            };

            btnGuardar.Enabled = false;
            try
            {
                if (_esEdicion) await _api.CorregirAsync(movimiento);
                else await _api.RegistrarAsync(movimiento);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }
    }
}
