namespace PromediadorNotas
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.nudP1 = new System.Windows.Forms.NumericUpDown();
            this.nudP2 = new System.Windows.Forms.NumericUpDown();
            this.nudP3 = new System.Windows.Forms.NumericUpDown();
            this.nudP4 = new System.Windows.Forms.NumericUpDown();
            this.pbProgreso = new System.Windows.Forms.ProgressBar();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.cmbMateria = new System.Windows.Forms.ComboBox();
            this.dgvMaterias = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPromedio = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudP1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterias)).BeginInit();
            this.SuspendLayout();
            // 
            // nudP1
            // 
            this.nudP1.DecimalPlaces = 1;
            this.nudP1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudP1.Location = new System.Drawing.Point(146, 70);
            this.nudP1.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            65536});
            this.nudP1.Name = "nudP1";
            this.nudP1.Size = new System.Drawing.Size(171, 22);
            this.nudP1.TabIndex = 0;
            // 
            // nudP2
            // 
            this.nudP2.DecimalPlaces = 1;
            this.nudP2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudP2.Location = new System.Drawing.Point(146, 124);
            this.nudP2.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            65536});
            this.nudP2.Name = "nudP2";
            this.nudP2.Size = new System.Drawing.Size(171, 22);
            this.nudP2.TabIndex = 1;
            // 
            // nudP3
            // 
            this.nudP3.DecimalPlaces = 1;
            this.nudP3.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudP3.Location = new System.Drawing.Point(146, 181);
            this.nudP3.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            65536});
            this.nudP3.Name = "nudP3";
            this.nudP3.Size = new System.Drawing.Size(171, 22);
            this.nudP3.TabIndex = 2;
            // 
            // nudP4
            // 
            this.nudP4.DecimalPlaces = 1;
            this.nudP4.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudP4.Location = new System.Drawing.Point(146, 237);
            this.nudP4.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            65536});
            this.nudP4.Name = "nudP4";
            this.nudP4.Size = new System.Drawing.Size(171, 22);
            this.nudP4.TabIndex = 3;
            // 
            // pbProgreso
            // 
            this.pbProgreso.Location = new System.Drawing.Point(36, 348);
            this.pbProgreso.Name = "pbProgreso";
            this.pbProgreso.Size = new System.Drawing.Size(576, 82);
            this.pbProgreso.TabIndex = 4;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(381, 140);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(183, 42);
            this.btnCalcular.TabIndex = 5;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // cmbMateria
            // 
            this.cmbMateria.FormattingEnabled = true;
            this.cmbMateria.Items.AddRange(new object[] {
            "Matemáticas",
            "Lenguaje y Literatura",
            "Ciencias Naturales",
            "Estudios Sociales",
            "Informática"});
            this.cmbMateria.Location = new System.Drawing.Point(381, 93);
            this.cmbMateria.Name = "cmbMateria";
            this.cmbMateria.Size = new System.Drawing.Size(183, 24);
            this.cmbMateria.TabIndex = 6;
            // 
            // dgvMaterias
            // 
            this.dgvMaterias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaterias.Location = new System.Drawing.Point(36, 461);
            this.dgvMaterias.Name = "dgvMaterias";
            this.dgvMaterias.ReadOnly = true;
            this.dgvMaterias.RowHeadersWidth = 51;
            this.dgvMaterias.RowTemplate.Height = 24;
            this.dgvMaterias.Size = new System.Drawing.Size(549, 143);
            this.dgvMaterias.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(33, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Periodo 1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(33, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Periodo 2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(33, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "Periodo 3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(33, 239);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "Periodo 4";
            // 
            // lblPromedio
            // 
            this.lblPromedio.AutoSize = true;
            this.lblPromedio.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPromedio.Location = new System.Drawing.Point(33, 309);
            this.lblPromedio.Name = "lblPromedio";
            this.lblPromedio.Size = new System.Drawing.Size(88, 20);
            this.lblPromedio.TabIndex = 12;
            this.lblPromedio.Text = "Promedio";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.Location = new System.Drawing.Point(250, 309);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(67, 20);
            this.lblEstado.TabIndex = 13;
            this.lblEstado.Text = "Estado";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(233, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(210, 29);
            this.label5.TabIndex = 14;
            this.label5.Text = "Control de Notas";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(546, 640);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(89, 27);
            this.btnSalir.TabIndex = 15;
            this.btnSalir.Text = "Salr";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(660, 679);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblPromedio);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvMaterias);
            this.Controls.Add(this.cmbMateria);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.pbProgreso);
            this.Controls.Add(this.nudP4);
            this.Controls.Add(this.nudP3);
            this.Controls.Add(this.nudP2);
            this.Controls.Add(this.nudP1);
            this.Name = "Form1";
            this.Text = "Control de Notas";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudP1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudP4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudP1;
        private System.Windows.Forms.NumericUpDown nudP2;
        private System.Windows.Forms.NumericUpDown nudP3;
        private System.Windows.Forms.NumericUpDown nudP4;
        private System.Windows.Forms.ProgressBar pbProgreso;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.ComboBox cmbMateria;
        private System.Windows.Forms.DataGridView dgvMaterias;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPromedio;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSalir;
    }
}

