namespace Login
{
    partial class RegenerarContrasena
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegenerarContrasena));
            this.lblregenerar = new System.Windows.Forms.Label();
            this.txtcorreo = new System.Windows.Forms.TextBox();
            this.tcodigo = new System.Windows.Forms.Timer(this.components);
            this.txtcodigo = new System.Windows.Forms.TextBox();
            this.lblreenviar = new System.Windows.Forms.Label();
            this.lblaceptar = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // lblregenerar
            // 
            this.lblregenerar.BackColor = System.Drawing.Color.Transparent;
            this.lblregenerar.Location = new System.Drawing.Point(506, 269);
            this.lblregenerar.Name = "lblregenerar";
            this.lblregenerar.Size = new System.Drawing.Size(189, 45);
            this.lblregenerar.TabIndex = 0;
            this.lblregenerar.Text = "                               ";
            this.lblregenerar.Click += new System.EventHandler(this.lblregenerar_Click);
            // 
            // txtcorreo
            // 
            this.txtcorreo.Location = new System.Drawing.Point(446, 218);
            this.txtcorreo.Name = "txtcorreo";
            this.txtcorreo.Size = new System.Drawing.Size(308, 26);
            this.txtcorreo.TabIndex = 1;
            // 
            // tcodigo
            // 
            this.tcodigo.Interval = 1000;
            this.tcodigo.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // txtcodigo
            // 
            this.txtcodigo.Location = new System.Drawing.Point(446, 218);
            this.txtcodigo.Name = "txtcodigo";
            this.txtcodigo.Size = new System.Drawing.Size(308, 26);
            this.txtcodigo.TabIndex = 2;
            // 
            // lblreenviar
            // 
            this.lblreenviar.BackColor = System.Drawing.Color.Transparent;
            this.lblreenviar.Location = new System.Drawing.Point(506, 328);
            this.lblreenviar.Name = "lblreenviar";
            this.lblreenviar.Size = new System.Drawing.Size(189, 45);
            this.lblreenviar.TabIndex = 3;
            this.lblreenviar.Text = "                               ";
            this.lblreenviar.Click += new System.EventHandler(this.lblreenviar_Click);
            // 
            // lblaceptar
            // 
            this.lblaceptar.BackColor = System.Drawing.Color.Transparent;
            this.lblaceptar.Location = new System.Drawing.Point(506, 269);
            this.lblaceptar.Name = "lblaceptar";
            this.lblaceptar.Size = new System.Drawing.Size(189, 45);
            this.lblaceptar.TabIndex = 4;
            this.lblaceptar.Text = "                               ";
            this.lblaceptar.Click += new System.EventHandler(this.lblaceptar_Click);
            // 
            // RegenerarContrasena
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblaceptar);
            this.Controls.Add(this.lblreenviar);
            this.Controls.Add(this.txtcodigo);
            this.Controls.Add(this.txtcorreo);
            this.Controls.Add(this.lblregenerar);
            this.DoubleBuffered = true;
            this.Name = "RegenerarContrasena";
            this.Text = "RegenerarContrasena";
            this.Load += new System.EventHandler(this.RegenerarContrasena_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.RegenerarContrasena_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblregenerar;
        private System.Windows.Forms.TextBox txtcorreo;
        private System.Windows.Forms.Timer tcodigo;
        private System.Windows.Forms.TextBox txtcodigo;
        private System.Windows.Forms.Label lblreenviar;
        private System.Windows.Forms.Label lblaceptar;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}