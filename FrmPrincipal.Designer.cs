namespace pryMartinezAppVenta
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblProducto = new Label();
            label3 = new Label();
            lblCantidad = new Label();
            cmdRegistar = new Button();
            cmdCancelar = new Button();
            mtbPrecio = new MaskedTextBox();
            cboProducto = new ComboBox();
            dtpFecha = new DateTimePicker();
            nudCantidad = new NumericUpDown();
            lblResultado = new Label();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(155, 122);
            label1.Name = "label1";
            label1.Size = new Size(61, 25);
            label1.TabIndex = 0;
            label1.Text = "Fecha";
            label1.Click += label1_Click;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProducto.Location = new Point(157, 187);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(89, 25);
            lblProducto.TabIndex = 1;
            lblProducto.Text = "Producto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(155, 312);
            label3.Name = "label3";
            label3.Size = new Size(138, 25);
            label3.TabIndex = 2;
            label3.Text = "Precio Unitario";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCantidad.Location = new Point(158, 249);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(88, 25);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad";
            // 
            // cmdRegistar
            // 
            cmdRegistar.Enabled = false;
            cmdRegistar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmdRegistar.Location = new Point(664, 391);
            cmdRegistar.Name = "cmdRegistar";
            cmdRegistar.Size = new Size(88, 38);
            cmdRegistar.TabIndex = 4;
            cmdRegistar.Text = "Registrar";
            cmdRegistar.UseVisualStyleBackColor = true;
            cmdRegistar.Click += cmdRegistar_Click;
            // 
            // cmdCancelar
            // 
            cmdCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmdCancelar.Location = new Point(547, 391);
            cmdCancelar.Name = "cmdCancelar";
            cmdCancelar.Size = new Size(92, 38);
            cmdCancelar.TabIndex = 5;
            cmdCancelar.Text = "Cancelar";
            cmdCancelar.UseVisualStyleBackColor = true;
            cmdCancelar.Click += cmdCancelar_Click;
            // 
            // mtbPrecio
            // 
            mtbPrecio.Enabled = false;
            mtbPrecio.Location = new Point(315, 317);
            mtbPrecio.Name = "mtbPrecio";
            mtbPrecio.Size = new Size(100, 23);
            mtbPrecio.TabIndex = 6;
            mtbPrecio.MaskInputRejected += maskedTextBox1_MaskInputRejected;
            // 
            // cboProducto
            // 
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(315, 187);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(121, 23);
            cboProducto.TabIndex = 7;
            cboProducto.SelectedIndexChanged += cboProducto_SelectedIndexChanged;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(306, 124);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(237, 23);
            dtpFecha.TabIndex = 8;
            // 
            // nudCantidad
            // 
            nudCantidad.Enabled = false;
            nudCantidad.Location = new Point(315, 255);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(83, 23);
            nudCantidad.TabIndex = 9;
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(203, 391);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(27, 15);
            lblResultado.TabIndex = 10;
            lblResultado.Text = "____";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResultado);
            Controls.Add(nudCantidad);
            Controls.Add(dtpFecha);
            Controls.Add(cboProducto);
            Controls.Add(mtbPrecio);
            Controls.Add(cmdCancelar);
            Controls.Add(cmdRegistar);
            Controls.Add(lblCantidad);
            Controls.Add(label3);
            Controls.Add(lblProducto);
            Controls.Add(label1);
            Name = "FrmPrincipal";
            Text = "Form1";
            Load += FrmPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblProducto;
        private Label label3;
        private Label lblCantidad;
        private Button cmdRegistar;
        private Button cmdCancelar;
        private MaskedTextBox mtbPrecio;
        private ComboBox cboProducto;
        private DateTimePicker dtpFecha;
        private NumericUpDown nudCantidad;
        private Label lblResultado;
    }
}
