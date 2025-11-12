namespace Examen_votaciones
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
            this.PbKanye = new System.Windows.Forms.PictureBox();
            this.PbTaylor = new System.Windows.Forms.PictureBox();
            this.Dvgdemocratas = new System.Windows.Forms.DataGridView();
            this.DtvRepublicanos = new System.Windows.Forms.DataGridView();
            this.Comboestados = new System.Windows.Forms.ComboBox();
            this.BtnagregarDemo = new System.Windows.Forms.Button();
            this.BtnEliminardemo = new System.Windows.Forms.Button();
            this.BtnAgregarrepu = new System.Windows.Forms.Button();
            this.BtnEliminarRepu = new System.Windows.Forms.Button();
            this.Btnreiniciar = new System.Windows.Forms.Button();
            this.Btnmostrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.PbKanye)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbTaylor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Dvgdemocratas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DtvRepublicanos)).BeginInit();
            this.SuspendLayout();
            // 
            // PbKanye
            // 
            this.PbKanye.Location = new System.Drawing.Point(77, 64);
            this.PbKanye.Name = "PbKanye";
            this.PbKanye.Size = new System.Drawing.Size(272, 188);
            this.PbKanye.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbKanye.TabIndex = 0;
            this.PbKanye.TabStop = false;
            // 
            // PbTaylor
            // 
            this.PbTaylor.Location = new System.Drawing.Point(611, 64);
            this.PbTaylor.Name = "PbTaylor";
            this.PbTaylor.Size = new System.Drawing.Size(272, 188);
            this.PbTaylor.TabIndex = 1;
            this.PbTaylor.TabStop = false;
            // 
            // Dvgdemocratas
            // 
            this.Dvgdemocratas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dvgdemocratas.Location = new System.Drawing.Point(33, 273);
            this.Dvgdemocratas.Name = "Dvgdemocratas";
            this.Dvgdemocratas.RowHeadersWidth = 51;
            this.Dvgdemocratas.RowTemplate.Height = 24;
            this.Dvgdemocratas.Size = new System.Drawing.Size(368, 191);
            this.Dvgdemocratas.TabIndex = 2;
            // 
            // DtvRepublicanos
            // 
            this.DtvRepublicanos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DtvRepublicanos.Location = new System.Drawing.Point(558, 273);
            this.DtvRepublicanos.Name = "DtvRepublicanos";
            this.DtvRepublicanos.RowHeadersWidth = 51;
            this.DtvRepublicanos.RowTemplate.Height = 24;
            this.DtvRepublicanos.Size = new System.Drawing.Size(368, 191);
            this.DtvRepublicanos.TabIndex = 3;
            // 
            // Comboestados
            // 
            this.Comboestados.FormattingEnabled = true;
            this.Comboestados.Location = new System.Drawing.Point(415, 119);
            this.Comboestados.Name = "Comboestados";
            this.Comboestados.Size = new System.Drawing.Size(121, 24);
            this.Comboestados.TabIndex = 4;
            // 
            // BtnagregarDemo
            // 
            this.BtnagregarDemo.Location = new System.Drawing.Point(33, 492);
            this.BtnagregarDemo.Name = "BtnagregarDemo";
            this.BtnagregarDemo.Size = new System.Drawing.Size(75, 36);
            this.BtnagregarDemo.TabIndex = 5;
            this.BtnagregarDemo.Text = "Agregar";
            this.BtnagregarDemo.UseVisualStyleBackColor = true;
            this.BtnagregarDemo.Click += new System.EventHandler(this.BtnagregarDemo_Click);
            // 
            // BtnEliminardemo
            // 
            this.BtnEliminardemo.Location = new System.Drawing.Point(326, 492);
            this.BtnEliminardemo.Name = "BtnEliminardemo";
            this.BtnEliminardemo.Size = new System.Drawing.Size(75, 23);
            this.BtnEliminardemo.TabIndex = 6;
            this.BtnEliminardemo.Text = "Eliminar";
            this.BtnEliminardemo.UseVisualStyleBackColor = true;
            this.BtnEliminardemo.Click += new System.EventHandler(this.BtnEliminardemo_Click);
            // 
            // BtnAgregarrepu
            // 
            this.BtnAgregarrepu.Location = new System.Drawing.Point(558, 492);
            this.BtnAgregarrepu.Name = "BtnAgregarrepu";
            this.BtnAgregarrepu.Size = new System.Drawing.Size(75, 36);
            this.BtnAgregarrepu.TabIndex = 7;
            this.BtnAgregarrepu.Text = "Agregar";
            this.BtnAgregarrepu.UseVisualStyleBackColor = true;
            this.BtnAgregarrepu.Click += new System.EventHandler(this.BtnAgregarrepu_Click);
            // 
            // BtnEliminarRepu
            // 
            this.BtnEliminarRepu.Location = new System.Drawing.Point(851, 492);
            this.BtnEliminarRepu.Name = "BtnEliminarRepu";
            this.BtnEliminarRepu.Size = new System.Drawing.Size(75, 23);
            this.BtnEliminarRepu.TabIndex = 8;
            this.BtnEliminarRepu.Text = "Eliminar";
            this.BtnEliminarRepu.UseVisualStyleBackColor = true;
            this.BtnEliminarRepu.Click += new System.EventHandler(this.BtnEliminarRepu_Click);
            // 
            // Btnreiniciar
            // 
            this.Btnreiniciar.Location = new System.Drawing.Point(436, 516);
            this.Btnreiniciar.Name = "Btnreiniciar";
            this.Btnreiniciar.Size = new System.Drawing.Size(75, 23);
            this.Btnreiniciar.TabIndex = 9;
            this.Btnreiniciar.Text = "Reiniciar";
            this.Btnreiniciar.UseVisualStyleBackColor = true;
            this.Btnreiniciar.Click += new System.EventHandler(this.Btnreiniciar_Click);
            // 
            // Btnmostrar
            // 
            this.Btnmostrar.Location = new System.Drawing.Point(436, 562);
            this.Btnmostrar.Name = "Btnmostrar";
            this.Btnmostrar.Size = new System.Drawing.Size(75, 23);
            this.Btnmostrar.TabIndex = 10;
            this.Btnmostrar.Text = "Mostrar";
            this.Btnmostrar.UseVisualStyleBackColor = true;
            this.Btnmostrar.Click += new System.EventHandler(this.Btnmostrar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 597);
            this.Controls.Add(this.Btnmostrar);
            this.Controls.Add(this.Btnreiniciar);
            this.Controls.Add(this.BtnEliminarRepu);
            this.Controls.Add(this.BtnAgregarrepu);
            this.Controls.Add(this.BtnEliminardemo);
            this.Controls.Add(this.BtnagregarDemo);
            this.Controls.Add(this.Comboestados);
            this.Controls.Add(this.DtvRepublicanos);
            this.Controls.Add(this.Dvgdemocratas);
            this.Controls.Add(this.PbTaylor);
            this.Controls.Add(this.PbKanye);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PbKanye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbTaylor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Dvgdemocratas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DtvRepublicanos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox PbKanye;
        private System.Windows.Forms.PictureBox PbTaylor;
        private System.Windows.Forms.DataGridView Dvgdemocratas;
        private System.Windows.Forms.DataGridView DtvRepublicanos;
        private System.Windows.Forms.ComboBox Comboestados;
        private System.Windows.Forms.Button BtnagregarDemo;
        private System.Windows.Forms.Button BtnEliminardemo;
        private System.Windows.Forms.Button BtnAgregarrepu;
        private System.Windows.Forms.Button BtnEliminarRepu;
        private System.Windows.Forms.Button Btnreiniciar;
        private System.Windows.Forms.Button Btnmostrar;
    }
}

