namespace Login
{
    partial class NuevoMaterial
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NuevoMaterial));
            this.lblnombre = new System.Windows.Forms.Label();
            this.lbldes = new System.Windows.Forms.Label();
            this.lbltipo = new System.Windows.Forms.Label();
            this.lblcant = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtdes = new System.Windows.Forms.TextBox();
            this.txttipo = new System.Windows.Forms.TextBox();
            this.txtcant = new System.Windows.Forms.TextBox();
            this.btnconfirmar = new System.Windows.Forms.Button();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // lblnombre
            // 
            this.lblnombre.AutoSize = true;
            this.lblnombre.Location = new System.Drawing.Point(448, 108);
            this.lblnombre.Name = "lblnombre";
            this.lblnombre.Size = new System.Drawing.Size(65, 20);
            this.lblnombre.TabIndex = 0;
            this.lblnombre.Text = "Nombre";
            // 
            // lbldes
            // 
            this.lbldes.AutoSize = true;
            this.lbldes.Location = new System.Drawing.Point(448, 149);
            this.lbldes.Name = "lbldes";
            this.lbldes.Size = new System.Drawing.Size(92, 20);
            this.lbldes.TabIndex = 1;
            this.lbldes.Text = "Descripción";
            // 
            // lbltipo
            // 
            this.lbltipo.AutoSize = true;
            this.lbltipo.Location = new System.Drawing.Point(448, 202);
            this.lbltipo.Name = "lbltipo";
            this.lbltipo.Size = new System.Drawing.Size(39, 20);
            this.lbltipo.TabIndex = 2;
            this.lbltipo.Text = "Tipo";
            // 
            // lblcant
            // 
            this.lblcant.AutoSize = true;
            this.lblcant.Location = new System.Drawing.Point(448, 238);
            this.lblcant.Name = "lblcant";
            this.lblcant.Size = new System.Drawing.Size(73, 20);
            this.lblcant.TabIndex = 3;
            this.lblcant.Text = "Cantidad";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(596, 102);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(174, 26);
            this.txtname.TabIndex = 4;
            // 
            // txtdes
            // 
            this.txtdes.Location = new System.Drawing.Point(596, 146);
            this.txtdes.Multiline = true;
            this.txtdes.Name = "txtdes";
            this.txtdes.Size = new System.Drawing.Size(174, 49);
            this.txtdes.TabIndex = 5;
            // 
            // txttipo
            // 
            this.txttipo.Location = new System.Drawing.Point(596, 202);
            this.txttipo.Name = "txttipo";
            this.txttipo.Size = new System.Drawing.Size(174, 26);
            this.txttipo.TabIndex = 6;
            // 
            // txtcant
            // 
            this.txtcant.Location = new System.Drawing.Point(596, 232);
            this.txtcant.Name = "txtcant";
            this.txtcant.Size = new System.Drawing.Size(174, 26);
            this.txtcant.TabIndex = 7;
            // 
            // btnconfirmar
            // 
            this.btnconfirmar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnconfirmar.Location = new System.Drawing.Point(470, 332);
            this.btnconfirmar.Name = "btnconfirmar";
            this.btnconfirmar.Size = new System.Drawing.Size(194, 58);
            this.btnconfirmar.TabIndex = 8;
            this.btnconfirmar.Text = "Confirmar";
            this.btnconfirmar.UseVisualStyleBackColor = false;
            this.btnconfirmar.Click += new System.EventHandler(this.btnconfirmar_Click);
            // 
            // NuevoMaterial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.btnconfirmar);
            this.Controls.Add(this.txtcant);
            this.Controls.Add(this.txttipo);
            this.Controls.Add(this.txtdes);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lblcant);
            this.Controls.Add(this.lbltipo);
            this.Controls.Add(this.lbldes);
            this.Controls.Add(this.lblnombre);
            this.DoubleBuffered = true;
            this.Name = "NuevoMaterial";
            this.Text = "NuevoMaterial";
            this.Load += new System.EventHandler(this.NuevoMaterial_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NuevoMaterial_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblnombre;
        private System.Windows.Forms.Label lbldes;
        private System.Windows.Forms.Label lbltipo;
        private System.Windows.Forms.Label lblcant;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtdes;
        private System.Windows.Forms.TextBox txttipo;
        private System.Windows.Forms.TextBox txtcant;
        private System.Windows.Forms.Button btnconfirmar;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}