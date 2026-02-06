namespace Login.ADMINISTRADOR
{
    partial class GESTIONUSUARIOS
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
            this.btndesbloquearusuario = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.listBoxDesbloqueados = new System.Windows.Forms.ListBox();
            this.listBoxBloqueados = new System.Windows.Forms.ListBox();
            this.lblvolver = new System.Windows.Forms.Label();
            this.btneliminarusuario = new System.Windows.Forms.Button();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // btndesbloquearusuario
            // 
            this.btndesbloquearusuario.AutoSize = true;
            this.btndesbloquearusuario.Location = new System.Drawing.Point(38, 388);
            this.btndesbloquearusuario.Name = "btndesbloquearusuario";
            this.btndesbloquearusuario.Size = new System.Drawing.Size(174, 51);
            this.btndesbloquearusuario.TabIndex = 1;
            this.btndesbloquearusuario.Text = "Desbloquear Usuario";
            this.btndesbloquearusuario.UseVisualStyleBackColor = true;
            this.btndesbloquearusuario.Click += new System.EventHandler(this.btndesbloquearusuario_Click);
            // 
            // button1
            // 
            this.button1.AutoSize = true;
            this.button1.Location = new System.Drawing.Point(608, 388);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(174, 51);
            this.button1.TabIndex = 2;
            this.button1.Text = "Desbloquear Usuario";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listBoxDesbloqueados
            // 
            this.listBoxDesbloqueados.FormattingEnabled = true;
            this.listBoxDesbloqueados.ItemHeight = 20;
            this.listBoxDesbloqueados.Location = new System.Drawing.Point(468, 137);
            this.listBoxDesbloqueados.Name = "listBoxDesbloqueados";
            this.listBoxDesbloqueados.Size = new System.Drawing.Size(308, 244);
            this.listBoxDesbloqueados.TabIndex = 4;
            // 
            // listBoxBloqueados
            // 
            this.listBoxBloqueados.FormattingEnabled = true;
            this.listBoxBloqueados.ItemHeight = 20;
            this.listBoxBloqueados.Location = new System.Drawing.Point(38, 137);
            this.listBoxBloqueados.Name = "listBoxBloqueados";
            this.listBoxBloqueados.Size = new System.Drawing.Size(308, 244);
            this.listBoxBloqueados.TabIndex = 5;
            // 
            // lblvolver
            // 
            this.lblvolver.BackColor = System.Drawing.Color.Transparent;
            this.lblvolver.Location = new System.Drawing.Point(674, 18);
            this.lblvolver.Name = "lblvolver";
            this.lblvolver.Size = new System.Drawing.Size(104, 17);
            this.lblvolver.TabIndex = 14;
            this.lblvolver.Text = "Volver Atrás";
            this.lblvolver.Click += new System.EventHandler(this.lblvolver_Click);
            // 
            // btneliminarusuario
            // 
            this.btneliminarusuario.AutoSize = true;
            this.btneliminarusuario.Location = new System.Drawing.Point(322, 388);
            this.btneliminarusuario.Name = "btneliminarusuario";
            this.btneliminarusuario.Size = new System.Drawing.Size(170, 51);
            this.btneliminarusuario.TabIndex = 15;
            this.btneliminarusuario.Text = "Eliminar Usuario";
            this.btneliminarusuario.UseVisualStyleBackColor = true;
            this.btneliminarusuario.Click += new System.EventHandler(this.btneliminarusuario_Click);
            // 
            // GESTIONUSUARIOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.btneliminarusuario);
            this.Controls.Add(this.lblvolver);
            this.Controls.Add(this.listBoxBloqueados);
            this.Controls.Add(this.listBoxDesbloqueados);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btndesbloquearusuario);
            this.Name = "GESTIONUSUARIOS";
            this.Text = "GESTIONUSUARIOS";
            this.Load += new System.EventHandler(this.GESTIONUSUARIOS_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GESTIONUSUARIOS_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btndesbloquearusuario;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox listBoxDesbloqueados;
        private System.Windows.Forms.ListBox listBoxBloqueados;
        private System.Windows.Forms.Label lblvolver;
        private System.Windows.Forms.Button btneliminarusuario;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}