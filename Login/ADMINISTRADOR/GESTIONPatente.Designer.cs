namespace Login.ADMINISTRADOR
{
    partial class GESTIONPatente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GESTIONPatente));
            this.listBoxUsuarios = new System.Windows.Forms.ListBox();
            this.lblvolver = new System.Windows.Forms.Label();
            this.btngestionar = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // listBoxUsuarios
            // 
            this.listBoxUsuarios.FormattingEnabled = true;
            this.listBoxUsuarios.ItemHeight = 20;
            this.listBoxUsuarios.Location = new System.Drawing.Point(206, 166);
            this.listBoxUsuarios.Name = "listBoxUsuarios";
            this.listBoxUsuarios.Size = new System.Drawing.Size(540, 224);
            this.listBoxUsuarios.TabIndex = 14;
            this.listBoxUsuarios.SelectedIndexChanged += new System.EventHandler(this.listBoxUsuarios_SelectedIndexChanged);
            // 
            // lblvolver
            // 
            this.lblvolver.BackColor = System.Drawing.Color.Transparent;
            this.lblvolver.Location = new System.Drawing.Point(670, 20);
            this.lblvolver.Name = "lblvolver";
            this.lblvolver.Size = new System.Drawing.Size(104, 17);
            this.lblvolver.TabIndex = 13;
            this.lblvolver.Text = "Volver Atrás";
            this.lblvolver.Click += new System.EventHandler(this.lblvolver_Click);
            // 
            // btngestionar
            // 
            this.btngestionar.BackColor = System.Drawing.Color.Transparent;
            this.btngestionar.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btngestionar.Location = new System.Drawing.Point(4, 109);
            this.btngestionar.Name = "btngestionar";
            this.btngestionar.Size = new System.Drawing.Size(182, 68);
            this.btngestionar.TabIndex = 46;
            this.btngestionar.Text = "          ";
            this.btngestionar.Click += new System.EventHandler(this.btnasignar_Click);
            this.btngestionar.MouseEnter += new System.EventHandler(this.btnasignar_MouseEnter);
            this.btngestionar.MouseLeave += new System.EventHandler(this.btnasignar_MouseLeave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(206, 123);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 20);
            this.label1.TabIndex = 48;
            this.label1.Text = "Listado de usuarios";
            // 
            // GESTIONPatente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btngestionar);
            this.Controls.Add(this.listBoxUsuarios);
            this.Controls.Add(this.lblvolver);
            this.Name = "GESTIONPatente";
            this.Text = "GESTIONPatente";
            this.Load += new System.EventHandler(this.GESTIONPatente_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GESTIONPatente_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ListBox listBoxUsuarios;
        private System.Windows.Forms.Label lblvolver;
        private System.Windows.Forms.Label btngestionar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}