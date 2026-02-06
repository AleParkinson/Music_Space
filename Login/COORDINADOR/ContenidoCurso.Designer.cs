namespace Login.COORDINADOR
{
    partial class ContenidoCurso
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
            this.lblvolver = new System.Windows.Forms.Label();
            this.grdcontenido = new System.Windows.Forms.DataGridView();
            this.btneliminar = new System.Windows.Forms.Button();
            this.btnagregar = new System.Windows.Forms.Button();
            this.btneditar = new System.Windows.Forms.Button();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.grdcontenido)).BeginInit();
            this.SuspendLayout();
            // 
            // lblvolver
            // 
            this.lblvolver.BackColor = System.Drawing.Color.Transparent;
            this.lblvolver.Location = new System.Drawing.Point(644, 402);
            this.lblvolver.Name = "lblvolver";
            this.lblvolver.Size = new System.Drawing.Size(152, 43);
            this.lblvolver.TabIndex = 3;
            this.lblvolver.Click += new System.EventHandler(this.lblvolver_Click_1);
            // 
            // grdcontenido
            // 
            this.grdcontenido.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdcontenido.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdcontenido.Location = new System.Drawing.Point(88, 88);
            this.grdcontenido.Name = "grdcontenido";
            this.grdcontenido.RowHeadersWidth = 62;
            this.grdcontenido.RowTemplate.Height = 28;
            this.grdcontenido.Size = new System.Drawing.Size(645, 292);
            this.grdcontenido.TabIndex = 2;
            // 
            // btneliminar
            // 
            this.btneliminar.AutoSize = true;
            this.btneliminar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btneliminar.Location = new System.Drawing.Point(454, 392);
            this.btneliminar.Name = "btneliminar";
            this.btneliminar.Size = new System.Drawing.Size(177, 45);
            this.btneliminar.TabIndex = 52;
            this.btneliminar.Text = "Editar";
            this.btneliminar.UseVisualStyleBackColor = false;
            this.btneliminar.Click += new System.EventHandler(this.btneliminar_Click);
            // 
            // btnagregar
            // 
            this.btnagregar.AutoSize = true;
            this.btnagregar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnagregar.Location = new System.Drawing.Point(272, 392);
            this.btnagregar.Name = "btnagregar";
            this.btnagregar.Size = new System.Drawing.Size(177, 45);
            this.btnagregar.TabIndex = 51;
            this.btnagregar.Text = "Editar";
            this.btnagregar.UseVisualStyleBackColor = false;
            this.btnagregar.Click += new System.EventHandler(this.btnagregar_Click);
            // 
            // btneditar
            // 
            this.btneditar.AutoSize = true;
            this.btneditar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btneditar.Location = new System.Drawing.Point(88, 392);
            this.btneditar.Name = "btneditar";
            this.btneditar.Size = new System.Drawing.Size(177, 45);
            this.btneditar.TabIndex = 50;
            this.btneditar.Text = "Editar";
            this.btneditar.UseVisualStyleBackColor = false;
            this.btneditar.Click += new System.EventHandler(this.btneditar_Click);
            // 
            // ContenidoCurso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.btneliminar);
            this.Controls.Add(this.btnagregar);
            this.Controls.Add(this.btneditar);
            this.Controls.Add(this.lblvolver);
            this.Controls.Add(this.grdcontenido);
            this.Name = "ContenidoCurso";
            this.Text = "ContenidoCurso";
            this.Load += new System.EventHandler(this.ContenidoCurso_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ContenidoCurso_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grdcontenido)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblvolver;
        private System.Windows.Forms.DataGridView grdcontenido;
        private System.Windows.Forms.Button btneliminar;
        private System.Windows.Forms.Button btnagregar;
        private System.Windows.Forms.Button btneditar;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}