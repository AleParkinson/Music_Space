namespace Login.ADMINISTRADOR
{
    partial class GestPatente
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
            this.listboxPatentesAsignadas = new System.Windows.Forms.ListBox();
            this.listBoxPatentesDisponibles = new System.Windows.Forms.ListBox();
            this.lblvolver = new System.Windows.Forms.Label();
            this.btndesasignar = new System.Windows.Forms.Button();
            this.btnasignar = new System.Windows.Forms.Button();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // listboxPatentesAsignadas
            // 
            this.listboxPatentesAsignadas.FormattingEnabled = true;
            this.listboxPatentesAsignadas.ItemHeight = 20;
            this.listboxPatentesAsignadas.Location = new System.Drawing.Point(26, 166);
            this.listboxPatentesAsignadas.Name = "listboxPatentesAsignadas";
            this.listboxPatentesAsignadas.Size = new System.Drawing.Size(280, 224);
            this.listboxPatentesAsignadas.TabIndex = 15;
            // 
            // listBoxPatentesDisponibles
            // 
            this.listBoxPatentesDisponibles.FormattingEnabled = true;
            this.listBoxPatentesDisponibles.ItemHeight = 20;
            this.listBoxPatentesDisponibles.Location = new System.Drawing.Point(486, 166);
            this.listBoxPatentesDisponibles.Name = "listBoxPatentesDisponibles";
            this.listBoxPatentesDisponibles.Size = new System.Drawing.Size(280, 224);
            this.listBoxPatentesDisponibles.TabIndex = 14;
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
            // btndesasignar
            // 
            this.btndesasignar.AutoSize = true;
            this.btndesasignar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btndesasignar.Location = new System.Drawing.Point(26, 395);
            this.btndesasignar.Name = "btndesasignar";
            this.btndesasignar.Size = new System.Drawing.Size(172, 35);
            this.btndesasignar.TabIndex = 12;
            this.btndesasignar.Text = "Quitar Patente";
            this.btndesasignar.UseVisualStyleBackColor = false;
            this.btndesasignar.Click += new System.EventHandler(this.btndesasignar_Click);
            // 
            // btnasignar
            // 
            this.btnasignar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnasignar.Location = new System.Drawing.Point(486, 395);
            this.btnasignar.Name = "btnasignar";
            this.btnasignar.Size = new System.Drawing.Size(166, 34);
            this.btnasignar.TabIndex = 11;
            this.btnasignar.Text = "Asignar Patente";
            this.btnasignar.UseVisualStyleBackColor = false;
            this.btnasignar.Click += new System.EventHandler(this.btnasignar_Click);
            // 
            // GestPatente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.listboxPatentesAsignadas);
            this.Controls.Add(this.listBoxPatentesDisponibles);
            this.Controls.Add(this.lblvolver);
            this.Controls.Add(this.btndesasignar);
            this.Controls.Add(this.btnasignar);
            this.Name = "GestPatente";
            this.Text = "PatenteQuitar";
            this.Load += new System.EventHandler(this.GestPatente_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GestPatente_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listboxPatentesAsignadas;
        private System.Windows.Forms.ListBox listBoxPatentesDisponibles;
        private System.Windows.Forms.Label lblvolver;
        private System.Windows.Forms.Button btndesasignar;
        private System.Windows.Forms.Button btnasignar;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}