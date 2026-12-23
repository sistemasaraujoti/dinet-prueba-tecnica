namespace Dinet.Client.WinForms
{
    partial class MovimientosForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.CheckBox chkFiltrarFecha;
        private System.Windows.Forms.DateTimePicker dtpFechaDesde;
        private System.Windows.Forms.DateTimePicker dtpFechaHasta;
        private System.Windows.Forms.Label lblTipoMovimiento;
        private System.Windows.Forms.ComboBox cmbTipoMovimiento;
        private System.Windows.Forms.Label lblNroDocumento;
        private System.Windows.Forms.TextBox txtNroDocumento;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvMovimientos;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label lblEstado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.chkFiltrarFecha = new System.Windows.Forms.CheckBox();
            this.dtpFechaDesde = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaHasta = new System.Windows.Forms.DateTimePicker();
            this.lblTipoMovimiento = new System.Windows.Forms.Label();
            this.cmbTipoMovimiento = new System.Windows.Forms.ComboBox();
            this.lblNroDocumento = new System.Windows.Forms.Label();
            this.txtNroDocumento = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dgvMovimientos = new System.Windows.Forms.DataGridView();
            this.panelAcciones = new System.Windows.Forms.Panel();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.lblEstado = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).BeginInit();
            this.panelFiltros.SuspendLayout();
            this.panelAcciones.SuspendLayout();
            this.SuspendLayout();
            //
            // panelFiltros
            //
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Height = 50;
            this.panelFiltros.Controls.Add(this.chkFiltrarFecha);
            this.panelFiltros.Controls.Add(this.dtpFechaDesde);
            this.panelFiltros.Controls.Add(this.dtpFechaHasta);
            this.panelFiltros.Controls.Add(this.lblTipoMovimiento);
            this.panelFiltros.Controls.Add(this.cmbTipoMovimiento);
            this.panelFiltros.Controls.Add(this.lblNroDocumento);
            this.panelFiltros.Controls.Add(this.txtNroDocumento);
            this.panelFiltros.Controls.Add(this.btnBuscar);
            //
            // chkFiltrarFecha
            //
            this.chkFiltrarFecha.Text = "Filtrar por fecha";
            this.chkFiltrarFecha.Location = new System.Drawing.Point(12, 15);
            this.chkFiltrarFecha.Size = new System.Drawing.Size(110, 23);
            this.chkFiltrarFecha.CheckedChanged += new System.EventHandler(this.chkFiltrarFecha_CheckedChanged);
            //
            // dtpFechaDesde
            //
            this.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDesde.Location = new System.Drawing.Point(128, 13);
            this.dtpFechaDesde.Size = new System.Drawing.Size(100, 23);
            this.dtpFechaDesde.Enabled = false;
            //
            // dtpFechaHasta
            //
            this.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaHasta.Location = new System.Drawing.Point(238, 13);
            this.dtpFechaHasta.Size = new System.Drawing.Size(100, 23);
            this.dtpFechaHasta.Enabled = false;
            //
            // lblTipoMovimiento
            //
            this.lblTipoMovimiento.Text = "Tipo:";
            this.lblTipoMovimiento.Location = new System.Drawing.Point(362, 16);
            this.lblTipoMovimiento.Size = new System.Drawing.Size(35, 20);
            //
            // cmbTipoMovimiento
            //
            this.cmbTipoMovimiento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoMovimiento.Location = new System.Drawing.Point(400, 13);
            this.cmbTipoMovimiento.Size = new System.Drawing.Size(160, 23);
            //
            // lblNroDocumento
            //
            this.lblNroDocumento.Text = "Nro. documento:";
            this.lblNroDocumento.Location = new System.Drawing.Point(572, 16);
            this.lblNroDocumento.Size = new System.Drawing.Size(100, 20);
            //
            // txtNroDocumento
            //
            this.txtNroDocumento.Location = new System.Drawing.Point(675, 13);
            this.txtNroDocumento.Size = new System.Drawing.Size(140, 23);
            //
            // btnBuscar
            //
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Location = new System.Drawing.Point(825, 12);
            this.btnBuscar.Size = new System.Drawing.Size(90, 25);
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            //
            // dgvMovimientos
            //
            this.dgvMovimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovimientos.AllowUserToAddRows = false;
            this.dgvMovimientos.AllowUserToDeleteRows = false;
            this.dgvMovimientos.ReadOnly = true;
            this.dgvMovimientos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovimientos.MultiSelect = false;
            this.dgvMovimientos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            //
            // panelAcciones
            //
            this.panelAcciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelAcciones.Height = 45;
            this.panelAcciones.Controls.Add(this.btnNuevo);
            this.panelAcciones.Controls.Add(this.btnEditar);
            this.panelAcciones.Controls.Add(this.btnEliminar);
            this.panelAcciones.Controls.Add(this.lblEstado);
            //
            // btnNuevo
            //
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Location = new System.Drawing.Point(12, 8);
            this.btnNuevo.Size = new System.Drawing.Size(90, 28);
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            //
            // btnEditar
            //
            this.btnEditar.Text = "Editar";
            this.btnEditar.Location = new System.Drawing.Point(108, 8);
            this.btnEditar.Size = new System.Drawing.Size(90, 28);
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            //
            // btnEliminar
            //
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Location = new System.Drawing.Point(204, 8);
            this.btnEliminar.Size = new System.Drawing.Size(90, 28);
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            //
            // lblEstado
            //
            this.lblEstado.Location = new System.Drawing.Point(310, 14);
            this.lblEstado.Size = new System.Drawing.Size(600, 20);
            this.lblEstado.ForeColor = System.Drawing.Color.DarkRed;
            //
            // MovimientosForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.dgvMovimientos);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelAcciones);
            this.Name = "MovimientosForm";
            this.Text = "Dinet - Gestión de inventario";
            this.Load += new System.EventHandler(this.MovimientosForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).EndInit();
            this.panelFiltros.ResumeLayout(false);
            this.panelAcciones.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
