namespace Inmobilaria_Eva2.Vistas.Contratos
{
    partial class frm_editar_contrato
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_Salir = new Button();
            btn_Cancelar = new Button();
            btn_Guardar = new Button();
            label1 = new Label();
            cmb_Agente = new ComboBox();
            txt_Fecha_Venta = new TextBox();
            label8 = new Label();
            txt_Monto_Final = new TextBox();
            label6 = new Label();
            label5 = new Label();
            txt_Vivienda = new TextBox();
            label4 = new Label();
            txt_Clliente = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label7 = new Label();
            lst_lista_clientes = new ListBox();
            lst_lista_viviendas = new ListBox();
            txt_Observaciones = new TextBox();
            label9 = new Label();
            SuspendLayout();
            // 
            // btn_Salir
            // 
            btn_Salir.BackColor = Color.FromArgb(0, 119, 182);
            btn_Salir.ForeColor = Color.White;
            btn_Salir.Location = new Point(14, 353);
            btn_Salir.Margin = new Padding(5);
            btn_Salir.Name = "btn_Salir";
            btn_Salir.Size = new Size(124, 49);
            btn_Salir.TabIndex = 9;
            btn_Salir.Text = "Salir";
            btn_Salir.UseVisualStyleBackColor = false;
            btn_Salir.Click += btn_Salir_Click;
            // 
            // btn_Cancelar
            // 
            btn_Cancelar.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar.ForeColor = Color.White;
            btn_Cancelar.Location = new Point(14, 276);
            btn_Cancelar.Margin = new Padding(5);
            btn_Cancelar.Name = "btn_Cancelar";
            btn_Cancelar.Size = new Size(124, 49);
            btn_Cancelar.TabIndex = 8;
            btn_Cancelar.Text = "Cancelar";
            btn_Cancelar.UseVisualStyleBackColor = false;
            btn_Cancelar.Click += btn_Cancelar_Click;
            // 
            // btn_Guardar
            // 
            btn_Guardar.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar.ForeColor = Color.White;
            btn_Guardar.Location = new Point(14, 201);
            btn_Guardar.Margin = new Padding(5);
            btn_Guardar.Name = "btn_Guardar";
            btn_Guardar.Size = new Size(124, 49);
            btn_Guardar.TabIndex = 7;
            btn_Guardar.Text = "Guardar";
            btn_Guardar.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(478, 9);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(229, 32);
            label1.TabIndex = 62;
            label1.Text = "EDITAR CONTRATOS";
            // 
            // cmb_Agente
            // 
            cmb_Agente.FormattingEnabled = true;
            cmb_Agente.Location = new Point(164, 102);
            cmb_Agente.Name = "cmb_Agente";
            cmb_Agente.Size = new Size(260, 39);
            cmb_Agente.TabIndex = 1;
            // 
            // txt_Fecha_Venta
            // 
            txt_Fecha_Venta.Location = new Point(164, 411);
            txt_Fecha_Venta.Margin = new Padding(5);
            txt_Fecha_Venta.MaxLength = 50;
            txt_Fecha_Venta.Name = "txt_Fecha_Venta";
            txt_Fecha_Venta.Size = new Size(257, 39);
            txt_Fecha_Venta.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.FromArgb(3, 4, 94);
            label8.Location = new Point(164, 374);
            label8.Margin = new Padding(5, 0, 5, 0);
            label8.Name = "label8";
            label8.Size = new Size(182, 32);
            label8.TabIndex = 105;
            label8.Text = "Fecha de Venta:";
            // 
            // txt_Monto_Final
            // 
            txt_Monto_Final.Location = new Point(164, 512);
            txt_Monto_Final.Margin = new Padding(5);
            txt_Monto_Final.MaxLength = 50;
            txt_Monto_Final.Name = "txt_Monto_Final";
            txt_Monto_Final.Size = new Size(257, 39);
            txt_Monto_Final.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(3, 4, 94);
            label6.Location = new Point(164, 475);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.Size = new Size(148, 32);
            label6.TabIndex = 103;
            label6.Text = "Monto Final:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(170, 270);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(111, 32);
            label5.TabIndex = 102;
            label5.Text = "Vivienda:";
            // 
            // txt_Vivienda
            // 
            txt_Vivienda.Location = new Point(164, 318);
            txt_Vivienda.Margin = new Padding(5);
            txt_Vivienda.MaxLength = 50;
            txt_Vivienda.Name = "txt_Vivienda";
            txt_Vivienda.ReadOnly = true;
            txt_Vivienda.Size = new Size(257, 39);
            txt_Vivienda.TabIndex = 96;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(170, 160);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(94, 32);
            label4.TabIndex = 101;
            label4.Text = "Cliente:";
            // 
            // txt_Clliente
            // 
            txt_Clliente.Location = new Point(164, 208);
            txt_Clliente.Margin = new Padding(5);
            txt_Clliente.MaxLength = 50;
            txt_Clliente.Name = "txt_Clliente";
            txt_Clliente.ReadOnly = true;
            txt_Clliente.Size = new Size(257, 39);
            txt_Clliente.TabIndex = 95;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(164, 54);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(96, 32);
            label2.TabIndex = 108;
            label2.Text = "Agente:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(439, 66);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(192, 32);
            label3.TabIndex = 109;
            label3.Text = "Lista de Clientes:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.FromArgb(3, 4, 94);
            label7.Location = new Point(881, 66);
            label7.Margin = new Padding(5, 0, 5, 0);
            label7.Name = "label7";
            label7.Size = new Size(209, 32);
            label7.TabIndex = 110;
            label7.Text = "Lista de Viviendas:";
            // 
            // lst_lista_clientes
            // 
            lst_lista_clientes.FormattingEnabled = true;
            lst_lista_clientes.ItemHeight = 31;
            lst_lista_clientes.Location = new Point(439, 120);
            lst_lista_clientes.Name = "lst_lista_clientes";
            lst_lista_clientes.Size = new Size(407, 407);
            lst_lista_clientes.TabIndex = 2;
            // 
            // lst_lista_viviendas
            // 
            lst_lista_viviendas.FormattingEnabled = true;
            lst_lista_viviendas.ItemHeight = 31;
            lst_lista_viviendas.Location = new Point(881, 120);
            lst_lista_viviendas.Name = "lst_lista_viviendas";
            lst_lista_viviendas.Size = new Size(407, 407);
            lst_lista_viviendas.TabIndex = 3;
            // 
            // txt_Observaciones
            // 
            txt_Observaciones.Location = new Point(164, 615);
            txt_Observaciones.Margin = new Padding(5);
            txt_Observaciones.MaxLength = 50;
            txt_Observaciones.Name = "txt_Observaciones";
            txt_Observaciones.Size = new Size(257, 39);
            txt_Observaciones.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.FromArgb(3, 4, 94);
            label9.Location = new Point(164, 578);
            label9.Margin = new Padding(5, 0, 5, 0);
            label9.Name = "label9";
            label9.Size = new Size(174, 32);
            label9.TabIndex = 132;
            label9.Text = "Observaciones:";
            // 
            // frm_editar_contrato
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(1300, 669);
            Controls.Add(txt_Observaciones);
            Controls.Add(label9);
            Controls.Add(lst_lista_viviendas);
            Controls.Add(lst_lista_clientes);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmb_Agente);
            Controls.Add(txt_Fecha_Venta);
            Controls.Add(label8);
            Controls.Add(txt_Monto_Final);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txt_Vivienda);
            Controls.Add(label4);
            Controls.Add(txt_Clliente);
            Controls.Add(label1);
            Controls.Add(btn_Salir);
            Controls.Add(btn_Cancelar);
            Controls.Add(btn_Guardar);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_editar_contrato";
            Text = "Editar Contrato";
            Load += frm_editar_contrato_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Salir;
        private Button btn_Cancelar;
        private Button btn_Guardar;
        private Label label1;
        private DataGridView dataGridView1;
        private ComboBox cmb_Tipo;
        private TextBox txt_Fecha_Venta;
        private Label label8;
        private TextBox txt_Monto_Final;
        private Label label6;
        private Label label5;
        private TextBox txt_Vivienda;
        private Label label4;
        private TextBox txt_Clliente;
        private Label label2;
        private Label label3;
        private Label label7;
        private ListBox lst_lista_clientes;
        private ListBox lst_lista_viviendas;
        private ComboBox cmb_Agente;
        private TextBox txt_Observaciones;
        private Label label9;
    }
}