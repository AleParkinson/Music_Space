namespace Login
{
    partial class EstudianteInscribirCurso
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EstudianteInscribirCurso));
            this.gbinscripcion = new System.Windows.Forms.GroupBox();
            this.cmbhorarios = new System.Windows.Forms.ComboBox();
            this.cmbdias = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbldias = new System.Windows.Forms.Label();
            this.btnmaterial = new System.Windows.Forms.Button();
            this.btninscripcion = new System.Windows.Forms.Button();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.gbinscripcion.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbinscripcion
            // 
            this.gbinscripcion.Controls.Add(this.cmbhorarios);
            this.gbinscripcion.Controls.Add(this.cmbdias);
            this.gbinscripcion.Controls.Add(this.label1);
            this.gbinscripcion.Controls.Add(this.lbldias);
            this.gbinscripcion.Location = new System.Drawing.Point(464, 128);
            this.gbinscripcion.Name = "gbinscripcion";
            this.gbinscripcion.Size = new System.Drawing.Size(280, 134);
            this.gbinscripcion.TabIndex = 0;
            this.gbinscripcion.TabStop = false;
            this.gbinscripcion.Text = "Inscripción";
            // 
            // cmbhorarios
            // 
            this.cmbhorarios.FormattingEnabled = true;
            this.cmbhorarios.Location = new System.Drawing.Point(142, 68);
            this.cmbhorarios.Name = "cmbhorarios";
            this.cmbhorarios.Size = new System.Drawing.Size(121, 28);
            this.cmbhorarios.TabIndex = 3;
            // 
            // cmbdias
            // 
            this.cmbdias.FormattingEnabled = true;
            this.cmbdias.Location = new System.Drawing.Point(142, 34);
            this.cmbdias.Name = "cmbdias";
            this.cmbdias.Size = new System.Drawing.Size(121, 28);
            this.cmbdias.TabIndex = 2;
            this.cmbdias.SelectedIndexChanged += new System.EventHandler(this.cmbdias_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Horarios";
            // 
            // lbldias
            // 
            this.lbldias.AutoSize = true;
            this.lbldias.Location = new System.Drawing.Point(46, 42);
            this.lbldias.Name = "lbldias";
            this.lbldias.Size = new System.Drawing.Size(41, 20);
            this.lbldias.TabIndex = 0;
            this.lbldias.Text = "Dias";
            // 
            // btnmaterial
            // 
            this.btnmaterial.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnmaterial.Location = new System.Drawing.Point(432, 335);
            this.btnmaterial.Name = "btnmaterial";
            this.btnmaterial.Size = new System.Drawing.Size(148, 69);
            this.btnmaterial.TabIndex = 6;
            this.btnmaterial.Text = "Ver Material Necesario";
            this.btnmaterial.UseVisualStyleBackColor = false;
            this.btnmaterial.Click += new System.EventHandler(this.btnmaterial_Click);
            // 
            // btninscripcion
            // 
            this.btninscripcion.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btninscripcion.Location = new System.Drawing.Point(606, 335);
            this.btninscripcion.Name = "btninscripcion";
            this.btninscripcion.Size = new System.Drawing.Size(152, 69);
            this.btninscripcion.TabIndex = 7;
            this.btninscripcion.Text = "Confirmar Inscripción";
            this.btninscripcion.UseVisualStyleBackColor = false;
            this.btninscripcion.Click += new System.EventHandler(this.btninscripcion_Click);
            // 
            // EstudianteInscribirCurso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.btninscripcion);
            this.Controls.Add(this.btnmaterial);
            this.Controls.Add(this.gbinscripcion);
            this.DoubleBuffered = true;
            this.Name = "EstudianteInscribirCurso";
            this.Text = "EstudianteInscribirCurso";
            this.Load += new System.EventHandler(this.EstudianteInscribirCurso_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EstudianteInscribirCurso_KeyDown);
            this.gbinscripcion.ResumeLayout(false);
            this.gbinscripcion.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbinscripcion;
        private System.Windows.Forms.Label lbldias;
        private System.Windows.Forms.ComboBox cmbhorarios;
        private System.Windows.Forms.ComboBox cmbdias;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnmaterial;
        private System.Windows.Forms.Button btninscripcion;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}