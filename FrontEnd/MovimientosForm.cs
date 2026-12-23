using System;
using System.Linq;
using System.Windows.Forms;
using Dinet.Client.WinForms.Models;
using Dinet.Client.WinForms.Services;

namespace Dinet.Client.WinForms
{
    public partial class MovimientosForm : Form
    {
        private readonly DinetApiClient _api = new DinetApiClient();

        public MovimientosForm()
        {
            InitializeComponent();
        }

        private async void MovimientosForm_Load(object sender, EventArgs e)
        {
            await CargarCatalogoTipoMovimientoAsync();
            await BuscarAsync();
        }

        private async System.Threading.Tasks.Task CargarCatalogoTipoMovimientoAsync()
        {
            try
            {
                var tipos = await _api.ListarTiposMovimientoAsync();
                cmbTipoMovimiento.Items.Clear();
                cmbTipoMovimiento.Items.Add(new CatalogoItemDto { Codigo = "", Descripcion = "SELECCIONAR" });
                foreach (var tipo in tipos) cmbTipoMovimiento.Items.Add(tipo);
                cmbTipoMovimiento.DisplayMember = "Descripcion";
                cmbTipoMovimiento.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void chkFiltrarFecha_CheckedChanged(object sender, EventArgs e)
        {
            dtpFechaDesde.Enabled = chkFiltrarFecha.Checked;
            dtpFechaHasta.Enabled = chkFiltrarFecha.Checked;
        }

        private async void btnBuscar_Click(object sender, EventArgs e) => await BuscarAsync();

        private async System.Threading.Tasks.Task BuscarAsync()
        {
            try
            {
                lblEstado.Text = "Buscando...";

                DateTime? fechaDesde = chkFiltrarFecha.Checked ? dtpFechaDesde.Value.Date : (DateTime?)null;
                DateTime? fechaHasta = chkFiltrarFecha.Checked ? dtpFechaHasta.Value.Date : (DateTime?)null;
                var tipoSeleccionado = cmbTipoMovimiento.SelectedItem as CatalogoItemDto;
                var tipoMovimiento = string.IsNullOrEmpty(tipoSeleccionado?.Codigo) ? null : tipoSeleccionado.Codigo;
                var nroDocumento = string.IsNullOrWhiteSpace(txtNroDocumento.Text) ? null : txtNroDocumento.Text.Trim();

                var resultado = await _api.ConsultarMovimientosAsync(fechaDesde, fechaHasta, tipoMovimiento, nroDocumento, 1, 200);

                dgvMovimientos.DataSource = resultado.Items;
                lblEstado.Text = $"{resultado.TotalRegistros} movimiento(s) encontrado(s).";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private MovimientoDto ObtenerFilaSeleccionada()
        {
            if (dgvMovimientos.CurrentRow?.DataBoundItem is MovimientoDto movimiento) return movimiento;
            MessageBox.Show("Selecciona un movimiento de la lista primero.", "Dinet",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        private async void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var form = new MovimientoEditForm(_api, null))
            {
                if (form.ShowDialog(this) == DialogResult.OK) await BuscarAsync();
            }
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            var seleccionado = ObtenerFilaSeleccionada();
            if (seleccionado == null) return;

            using (var form = new MovimientoEditForm(_api, seleccionado))
            {
                if (form.ShowDialog(this) == DialogResult.OK) await BuscarAsync();
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            var seleccionado = ObtenerFilaSeleccionada();
            if (seleccionado == null) return;

            var confirmar = MessageBox.Show(
                $"¿Eliminar el movimiento {seleccionado.NroDocumento} ({seleccionado.TipoMovimiento})?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmar != DialogResult.Yes) return;

            try
            {
                await _api.EliminarAsync(new MovimientoKeyDto
                {
                    CodCia = seleccionado.CodCia,
                    CompaniaVenta3 = seleccionado.CompaniaVenta3,
                    AlmacenVenta = seleccionado.AlmacenVenta,
                    TipoMovimiento = seleccionado.TipoMovimiento,
                    TipoDocumento = seleccionado.TipoDocumento,
                    NroDocumento = seleccionado.NroDocumento,
                    CodItem = seleccionado.CodItem
                });

                await BuscarAsync();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void MostrarError(Exception ex)
        {
            lblEstado.Text = string.Empty;
            MessageBox.Show(ex.Message, "Dinet", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
