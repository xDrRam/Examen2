namespace Examen2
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
            dataGridView1 = new DataGridView();
            btnActualizar = new Button();
            cboSocio = new ComboBox();
            cboLibro = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            dtpInicio = new DateTimePicker();
            dtpLimite = new DateTimePicker();
            Fecha = new Label();
            label3 = new Label();
            btnGuardar = new Button();
            dgvReporte = new DataGridView();
            btnReporte = new Button();
            btnDevolver = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(45, 9);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(792, 473);
            dataGridView1.TabIndex = 0;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(899, 307);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 46);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // cboSocio
            // 
            cboSocio.FormattingEnabled = true;
            cboSocio.Location = new Point(1123, 92);
            cboSocio.Name = "cboSocio";
            cboSocio.Size = new Size(242, 40);
            cboSocio.TabIndex = 2;
            cboSocio.SelectedIndexChanged += cboSocio_SelectedIndexChanged;
            // 
            // cboLibro
            // 
            cboLibro.FormattingEnabled = true;
            cboLibro.Location = new Point(1113, 242);
            cboLibro.Name = "cboLibro";
            cboLibro.Size = new Size(242, 40);
            cboLibro.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1405, 96);
            label1.Name = "label1";
            label1.Size = new Size(69, 32);
            label1.TabIndex = 4;
            label1.Text = "socio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1407, 238);
            label2.Name = "label2";
            label2.Size = new Size(62, 32);
            label2.TabIndex = 5;
            label2.Text = "libro";
            // 
            // dtpInicio
            // 
            dtpInicio.Location = new Point(1119, 318);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(400, 39);
            dtpInicio.TabIndex = 6;
            // 
            // dtpLimite
            // 
            dtpLimite.Location = new Point(1113, 446);
            dtpLimite.Name = "dtpLimite";
            dtpLimite.Size = new Size(400, 39);
            dtpLimite.TabIndex = 7;
            // 
            // Fecha
            // 
            Fecha.AutoSize = true;
            Fecha.Location = new Point(1593, 314);
            Fecha.Name = "Fecha";
            Fecha.Size = new Size(136, 32);
            Fecha.TabIndex = 8;
            Fecha.Text = "fecha inicio";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(1583, 450);
            label3.Name = "label3";
            label3.Size = new Size(139, 32);
            label3.TabIndex = 9;
            label3.Text = "fecha limite";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(1323, 542);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 46);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dgvReporte
            // 
            dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporte.Location = new Point(45, 530);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.RowHeadersWidth = 82;
            dgvReporte.Size = new Size(792, 392);
            dgvReporte.TabIndex = 11;
            dgvReporte.CellFormatting += dgvReporte_CellFormatting;
            // 
            // btnReporte
            // 
            btnReporte.Location = new Point(915, 746);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(150, 46);
            btnReporte.TabIndex = 12;
            btnReporte.Text = "Ver Reporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(291, 950);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(218, 46);
            btnDevolver.TabIndex = 13;
            btnDevolver.Text = "Devolver libro";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1788, 978);
            Controls.Add(btnDevolver);
            Controls.Add(btnReporte);
            Controls.Add(dgvReporte);
            Controls.Add(btnGuardar);
            Controls.Add(label3);
            Controls.Add(Fecha);
            Controls.Add(dtpLimite);
            Controls.Add(dtpInicio);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cboLibro);
            Controls.Add(cboSocio);
            Controls.Add(btnActualizar);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Ram 24130823";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnActualizar;
        private ComboBox cboSocio;
        private ComboBox cboLibro;
        private Label label1;
        private Label label2;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpLimite;
        private Label Fecha;
        private Label label3;
        private Button btnGuardar;
        private DataGridView dgvReporte;
        private Button btnReporte;
        private Button btnDevolver;
    }
}
