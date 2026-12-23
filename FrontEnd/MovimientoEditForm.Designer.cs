namespace Dinet.Client.WinForms
{
    partial class MovimientoEditForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblCodCia;
        private System.Windows.Forms.TextBox txtCodCia;
        private System.Windows.Forms.Label lblCompaniaVenta3;
        private System.Windows.Forms.TextBox txtCompaniaVenta3;
        private System.Windows.Forms.Label lblAlmacenVenta;
        private System.Windows.Forms.TextBox txtAlmacenVenta;
        private System.Windows.Forms.Label lblTipoMovimiento;
        private System.Windows.Forms.ComboBox cmbTipoMovimiento;
        private System.Windows.Forms.Label lblTipoDocumento;
        private System.Windows.Forms.ComboBox cmbTipoDocumento;
        private System.Windows.Forms.Label lblNroDocumento;
        private System.Windows.Forms.TextBox txtNroDocumento;
        private System.Windows.Forms.Label lblCodItem;
        private System.Windows.Forms.TextBox txtCodItem;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.TextBox txtProveedor;
        private System.Windows.Forms.Label lblAlmacenDestino;
        private System.Windows.Forms.TextBox txtAlmacenDestino;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Label lblFechaTransaccion;
        private System.Windows.Forms.DateTimePicker dtpFechaTransaccion;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCodCia = new System.Windows.Forms.Label();
            this.txtCodCia = new System.Windows.Forms.TextBox();
            this.lblCompaniaVenta3 = new System.Windows.Forms.Label();
            this.txtCompaniaVenta3 = new System.Windows.Forms.TextBox();
            this.lblAlmacenVenta = new System.Windows.Forms.Label();
            this.txtAlmacenVenta = new System.Windows.Forms.TextBox();
            this.lblTipoMovimiento = new System.Windows.Forms.Label();
            this.cmbTipoMovimiento = new System.Windows.Forms.ComboBox();
            this.lblTipoDocumento = new System.Windows.Forms.Label();
            this.cmbTipoDocumento = new System.Windows.Forms.ComboBox();
            this.lblNroDocumento = new System.Windows.Forms.Label();
            this.txtNroDocumento = new System.Windows.Forms.TextBox();
            this.lblCodItem = new System.Windows.Forms.Label();
            this.txtCodItem = new System.Windows.Forms.TextBox();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.txtProveedor = new System.Windows.Forms.TextBox();
            this.lblAlmacenDestino = new System.Windows.Forms.Label();
            this.txtAlmacenDestino = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblFechaTransaccion = new System.Windows.Forms.Label();
            this.dtpFechaTransaccion = new System.Windows.Forms.DateTimePicker();
            this.lblError = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.SuspendLayout();
            //
            // lblCodCia
            //
            this.lblCodCia.AutoSize = true;
            this.lblCodCia.Location = new System.Drawing.Point(20, 23);
            this.lblCodCia.Text = "Cod. compañía:";
            //
            // txtCodCia
            //
            this.txtCodCia.Location = new System.Drawing.Point(150, 20);
            this.txtCodCia.Width = 220;
            //
            // lblCompaniaVenta3
            //
            this.lblCompaniaVenta3.AutoSize = true;
            this.lblCompaniaVenta3.Location = new System.Drawing.Point(20, 55);
            this.lblCompaniaVenta3.Text = "Compañía venta:";
            //
            // txtCompaniaVenta3
            //
            this.txtCompaniaVenta3.Location = new System.Drawing.Point(150, 52);
            this.txtCompaniaVenta3.Width = 220;
            //
            // lblAlmacenVenta
            //
            this.lblAlmacenVenta.AutoSize = true;
            this.lblAlmacenVenta.Location = new System.Drawing.Point(20, 87);
            this.lblAlmacenVenta.Text = "Almacén origen:";
            //
            // txtAlmacenVenta
            //
            this.txtAlmacenVenta.Location = new System.Drawing.Point(150, 84);
            this.txtAlmacenVenta.Width = 220;
            //
            // lblTipoMovimiento
            //
            this.lblTipoMovimiento.AutoSize = true;
            this.lblTipoMovimiento.Location = new System.Drawing.Point(20, 119);
            this.lblTipoMovimiento.Text = "Tipo movimiento:";
            //
            // cmbTipoMovimiento
            //
            this.cmbTipoMovimiento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoMovimiento.DisplayMember = "Descripcion";
            this.cmbTipoMovimiento.Location = new System.Drawing.Point(150, 116);
            this.cmbTipoMovimiento.Width = 220;
            this.cmbTipoMovimiento.SelectedIndexChanged += new System.EventHandler(this.cmbTipoMovimiento_SelectedIndexChanged);
            //
            // lblTipoDocumento
            //
            this.lblTipoDocumento.AutoSize = true;
            this.lblTipoDocumento.Location = new System.Drawing.Point(20, 151);
            this.lblTipoDocumento.Text = "Tipo documento:";
            //
            // cmbTipoDocumento
            //
            this.cmbTipoDocumento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoDocumento.DisplayMember = "Descripcion";
            this.cmbTipoDocumento.Location = new System.Drawing.Point(150, 148);
            this.cmbTipoDocumento.Width = 220;
            //
            // lblNroDocumento
            //
            this.lblNroDocumento.AutoSize = true;
            this.lblNroDocumento.Location = new System.Drawing.Point(20, 183);
            this.lblNroDocumento.Text = "Nro. documento:";
            //
            // txtNroDocumento
            //
            this.txtNroDocumento.Location = new System.Drawing.Point(150, 180);
            this.txtNroDocumento.Width = 220;
            //
            // lblCodItem
            //
            this.lblCodItem.AutoSize = true;
            this.lblCodItem.Location = new System.Drawing.Point(20, 215);
            this.lblCodItem.Text = "Ítem:";
            //
            // txtCodItem
            //
            this.txtCodItem.Location = new System.Drawing.Point(150, 212);
            this.txtCodItem.Width = 220;
            //
            // lblProveedor
            //
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Location = new System.Drawing.Point(20, 247);
            this.lblProveedor.Text = "Proveedor:";
            //
            // txtProveedor
            //
            this.txtProveedor.Location = new System.Drawing.Point(150, 244);
            this.txtProveedor.Width = 220;
            //
            // lblAlmacenDestino
            //
            this.lblAlmacenDestino.AutoSize = true;
            this.lblAlmacenDestino.Location = new System.Drawing.Point(20, 279);
            this.lblAlmacenDestino.Text = "Almacén destino:";
            //
            // txtAlmacenDestino
            //
            this.txtAlmacenDestino.Location = new System.Drawing.Point(150, 276);
            this.txtAlmacenDestino.Width = 220;
            //
            // lblCantidad
            //
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(20, 311);
            this.lblCantidad.Text = "Cantidad:";
            //
            // numCantidad
            //
            this.numCantidad.Location = new System.Drawing.Point(150, 308);
            this.numCantidad.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numCantidad.Width = 100;
            //
            // lblFechaTransaccion
            //
            this.lblFechaTransaccion.AutoSize = true;
            this.lblFechaTransaccion.Location = new System.Drawing.Point(20, 343);
            this.lblFechaTransaccion.Text = "Fecha:";
            //
            // dtpFechaTransaccion
            //
            this.dtpFechaTransaccion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaTransaccion.Location = new System.Drawing.Point(150, 340);
            this.dtpFechaTransaccion.Width = 120;
            //
            // lblError
            //
            this.lblError.ForeColor = System.Drawing.Color.DarkRed;
            this.lblError.Location = new System.Drawing.Point(20, 377);
            this.lblError.Size = new System.Drawing.Size(350, 40);
            //
            // btnGuardar
            //
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(150, 422);
            this.btnGuardar.Size = new System.Drawing.Size(100, 30);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            //
            // btnCancelar
            //
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Location = new System.Drawing.Point(260, 422);
            this.btnCancelar.Size = new System.Drawing.Size(100, 30);
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            //
            // MovimientoEditForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 482);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Movimiento de inventario";
            this.Controls.Add(this.lblCodCia);
            this.Controls.Add(this.txtCodCia);
            this.Controls.Add(this.lblCompaniaVenta3);
            this.Controls.Add(this.txtCompaniaVenta3);
            this.Controls.Add(this.lblAlmacenVenta);
            this.Controls.Add(this.txtAlmacenVenta);
            this.Controls.Add(this.lblTipoMovimiento);
            this.Controls.Add(this.cmbTipoMovimiento);
            this.Controls.Add(this.lblTipoDocumento);
            this.Controls.Add(this.cmbTipoDocumento);
            this.Controls.Add(this.lblNroDocumento);
            this.Controls.Add(this.txtNroDocumento);
            this.Controls.Add(this.lblCodItem);
            this.Controls.Add(this.txtCodItem);
            this.Controls.Add(this.lblProveedor);
            this.Controls.Add(this.txtProveedor);
            this.Controls.Add(this.lblAlmacenDestino);
            this.Controls.Add(this.txtAlmacenDestino);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.numCantidad);
            this.Controls.Add(this.lblFechaTransaccion);
            this.Controls.Add(this.dtpFechaTransaccion);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
