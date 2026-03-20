namespace pjVenta
{
    partial class Form1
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
            cboProducto = new ComboBox();
            txtCantidad = new TextBox();
            label2 = new Label();
            btnComprar = new Button();
            listBox1 = new ListBox();
            listBox2 = new ListBox();
            listBox3 = new ListBox();
            listBox4 = new ListBox();
            listBox5 = new ListBox();
            btnLimpiar = new Button();
            btnSalir = new Button();
            labeldesc = new Label();
            labelneto = new Label();
            lblSubtotal = new TextBox();
            lblNeto = new TextBox();
            lblDescuento = new TextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(195, 9);
            label1.Name = "label1";
            label1.Size = new Size(214, 31);
            label1.TabIndex = 0;
            label1.Text = "Venta de productos";
            label1.Click += label1_Click;
            // 
            // cboProducto
            // 
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(14, 60);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(395, 28);
            cboProducto.TabIndex = 1;
            cboProducto.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(448, 60);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(125, 27);
            txtCantidad.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(448, 43);
            label2.Name = "label2";
            label2.Size = new Size(143, 20);
            label2.TabIndex = 3;
            label2.Text = "Cantidad Comprada";
            label2.Click += label2_Click;
            // 
            // btnComprar
            // 
            btnComprar.Location = new Point(92, 117);
            btnComprar.Name = "btnComprar";
            btnComprar.Size = new Size(416, 44);
            btnComprar.TabIndex = 4;
            btnComprar.Text = "COMPRAR";
            btnComprar.UseVisualStyleBackColor = true;
            btnComprar.Click += btnComprar_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(24, 186);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(39, 184);
            listBox1.TabIndex = 5;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(92, 186);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(149, 184);
            listBox2.TabIndex = 6;
            // 
            // listBox3
            // 
            listBox3.FormattingEnabled = true;
            listBox3.Location = new Point(262, 186);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(68, 184);
            listBox3.TabIndex = 7;
            listBox3.SelectedIndexChanged += listBox3_SelectedIndexChanged;
            // 
            // listBox4
            // 
            listBox4.FormattingEnabled = true;
            listBox4.Location = new Point(357, 186);
            listBox4.Name = "listBox4";
            listBox4.Size = new Size(68, 184);
            listBox4.TabIndex = 8;
            // 
            // listBox5
            // 
            listBox5.FormattingEnabled = true;
            listBox5.Location = new Point(462, 186);
            listBox5.Name = "listBox5";
            listBox5.Size = new Size(111, 184);
            listBox5.TabIndex = 9;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(24, 390);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(117, 35);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(24, 431);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(117, 35);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // labeldesc
            // 
            labeldesc.AutoSize = true;
            labeldesc.Location = new Point(327, 431);
            labeldesc.Name = "labeldesc";
            labeldesc.Size = new Size(91, 20);
            labeldesc.TabIndex = 13;
            labeldesc.Text = "Descuento $";
            labeldesc.Click += label3_Click;
            // 
            // labelneto
            // 
            labelneto.AutoSize = true;
            labelneto.Location = new Point(309, 459);
            labelneto.Name = "labelneto";
            labelneto.Size = new Size(109, 20);
            labelneto.TabIndex = 14;
            labelneto.Text = "Neto a pagar $";
            labelneto.Click += lblNeto_Click;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Location = new Point(424, 398);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(125, 27);
            lblSubtotal.TabIndex = 15;
            // 
            // lblNeto
            // 
            lblNeto.Location = new Point(424, 459);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new Size(125, 27);
            lblNeto.TabIndex = 16;
            // 
            // lblDescuento
            // 
            lblDescuento.Location = new Point(424, 428);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(125, 27);
            lblDescuento.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(341, 401);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 18;
            label3.Text = "Subtotal $";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(610, 492);
            Controls.Add(label3);
            Controls.Add(lblDescuento);
            Controls.Add(lblNeto);
            Controls.Add(lblSubtotal);
            Controls.Add(labelneto);
            Controls.Add(labeldesc);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(listBox5);
            Controls.Add(listBox4);
            Controls.Add(listBox3);
            Controls.Add(listBox2);
            Controls.Add(listBox1);
            Controls.Add(btnComprar);
            Controls.Add(label2);
            Controls.Add(txtCantidad);
            Controls.Add(cboProducto);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Venta de cuadernos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboProducto;
        private TextBox txtCantidad;
        private Label label2;
        private Button btnComprar;
        private ListBox listBox1;
        private ListBox listBox2;
        private ListBox listBox3;
        private ListBox listBox4;
        private ListBox listBox5;
        private Button btnLimpiar;
        private Button btnSalir;
        private Label labeldesc;
        private Label labelneto;
        private TextBox lblSubtotal;
        private TextBox lblNeto;
        private TextBox lblDescuento;
        private Label label3;
    }
}
