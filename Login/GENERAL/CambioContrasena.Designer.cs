namespace Login
{
    partial class CambioContrasena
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CambioContrasena));
            this.txtcontra = new System.Windows.Forms.TextBox();
            this.txtnewcontra = new System.Windows.Forms.TextBox();
            this.lblcofirmar = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // txtcontra
            // 
            this.txtcontra.Location = new System.Drawing.Point(446, 152);
            this.txtcontra.Name = "txtcontra";
            this.txtcontra.Size = new System.Drawing.Size(307, 26);
            this.txtcontra.TabIndex = 0;
            // 
            // txtnewcontra
            // 
            this.txtnewcontra.Location = new System.Drawing.Point(446, 212);
            this.txtnewcontra.Name = "txtnewcontra";
            this.txtnewcontra.Size = new System.Drawing.Size(307, 26);
            this.txtnewcontra.TabIndex = 1;
            // 
            // lblcofirmar
            // 
            this.lblcofirmar.BackColor = System.Drawing.Color.Transparent;
            this.lblcofirmar.Location = new System.Drawing.Point(512, 262);
            this.lblcofirmar.Name = "lblcofirmar";
            this.lblcofirmar.Size = new System.Drawing.Size(180, 40);
            this.lblcofirmar.TabIndex = 2;
            this.lblcofirmar.Click += new System.EventHandler(this.lblcofirmar_Click);
            // 
            // CambioContrasena
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblcofirmar);
            this.Controls.Add(this.txtnewcontra);
            this.Controls.Add(this.txtcontra);
            this.DoubleBuffered = true;
            this.Name = "CambioContrasena";
            this.Text = "CambioContrasena";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CambioContrasena_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtcontra;
        private System.Windows.Forms.TextBox txtnewcontra;
        private System.Windows.Forms.Label lblcofirmar;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}