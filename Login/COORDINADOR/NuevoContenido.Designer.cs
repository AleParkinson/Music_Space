namespace Login.COORDINADOR
{
    partial class NuevoContenido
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NuevoContenido));
            this.btnconfirmar = new System.Windows.Forms.Button();
            this.txtdes = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.lbldes = new System.Windows.Forms.Label();
            this.lblnombre = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // btnconfirmar
            // 
            this.btnconfirmar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnconfirmar.Location = new System.Drawing.Point(566, 337);
            this.btnconfirmar.Name = "btnconfirmar";
            this.btnconfirmar.Size = new System.Drawing.Size(194, 58);
            this.btnconfirmar.TabIndex = 17;
            this.btnconfirmar.Text = "Confirmar";
            this.btnconfirmar.UseVisualStyleBackColor = false;
            this.btnconfirmar.Click += new System.EventHandler(this.btnconfirmar_Click);
            // 
            // txtdes
            // 
            this.txtdes.Location = new System.Drawing.Point(586, 198);
            this.txtdes.Multiline = true;
            this.txtdes.Name = "txtdes";
            this.txtdes.Size = new System.Drawing.Size(174, 96);
            this.txtdes.TabIndex = 14;
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(586, 152);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(174, 26);
            this.txtname.TabIndex = 13;
            // 
            // lbldes
            // 
            this.lbldes.AutoSize = true;
            this.lbldes.Location = new System.Drawing.Point(440, 202);
            this.lbldes.Name = "lbldes";
            this.lbldes.Size = new System.Drawing.Size(92, 20);
            this.lbldes.TabIndex = 10;
            this.lbldes.Text = "Descripción";
            // 
            // lblnombre
            // 
            this.lblnombre.AutoSize = true;
            this.lblnombre.Location = new System.Drawing.Point(440, 160);
            this.lblnombre.Name = "lblnombre";
            this.lblnombre.Size = new System.Drawing.Size(65, 20);
            this.lblnombre.TabIndex = 9;
            this.lblnombre.Text = "Nombre";
            // 
            // NuevoContenido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.btnconfirmar);
            this.Controls.Add(this.txtdes);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lbldes);
            this.Controls.Add(this.lblnombre);
            this.DoubleBuffered = true;
            this.Name = "NuevoContenido";
            this.Text = "NuevoMaterial";
            this.Load += new System.EventHandler(this.NuevoContenido_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NuevoContenido_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnconfirmar;
        private System.Windows.Forms.TextBox txtdes;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label lbldes;
        private System.Windows.Forms.Label lblnombre;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}