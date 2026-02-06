namespace Login.PROFESOR
{
    partial class NuevaEvaluacion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NuevaEvaluacion));
            this.btnconfirmar = new System.Windows.Forms.Button();
            this.txttipo = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.lbltipo = new System.Windows.Forms.Label();
            this.lbldes = new System.Windows.Forms.Label();
            this.lblnombre = new System.Windows.Forms.Label();
            this.txtfecha1 = new System.Windows.Forms.DateTimePicker();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // btnconfirmar
            // 
            this.btnconfirmar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnconfirmar.Location = new System.Drawing.Point(468, 340);
            this.btnconfirmar.Name = "btnconfirmar";
            this.btnconfirmar.Size = new System.Drawing.Size(194, 58);
            this.btnconfirmar.TabIndex = 17;
            this.btnconfirmar.Text = "Confirmar";
            this.btnconfirmar.UseVisualStyleBackColor = false;
            this.btnconfirmar.Click += new System.EventHandler(this.btnconfirmar_Click);
            // 
            // txttipo
            // 
            this.txttipo.Location = new System.Drawing.Point(556, 228);
            this.txttipo.Name = "txttipo";
            this.txttipo.Size = new System.Drawing.Size(212, 26);
            this.txttipo.TabIndex = 15;
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(556, 108);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(212, 26);
            this.txtname.TabIndex = 13;
            // 
            // lbltipo
            // 
            this.lbltipo.AutoSize = true;
            this.lbltipo.Location = new System.Drawing.Point(424, 231);
            this.lbltipo.Name = "lbltipo";
            this.lbltipo.Size = new System.Drawing.Size(39, 20);
            this.lbltipo.TabIndex = 11;
            this.lbltipo.Text = "Tipo";
            // 
            // lbldes
            // 
            this.lbldes.AutoSize = true;
            this.lbldes.Location = new System.Drawing.Point(424, 174);
            this.lbldes.Name = "lbldes";
            this.lbldes.Size = new System.Drawing.Size(54, 20);
            this.lbldes.TabIndex = 10;
            this.lbldes.Text = "Fecha";
            // 
            // lblnombre
            // 
            this.lblnombre.AutoSize = true;
            this.lblnombre.Location = new System.Drawing.Point(424, 114);
            this.lblnombre.Name = "lblnombre";
            this.lblnombre.Size = new System.Drawing.Size(65, 20);
            this.lblnombre.TabIndex = 9;
            this.lblnombre.Text = "Nombre";
            // 
            // txtfecha1
            // 
            this.txtfecha1.Location = new System.Drawing.Point(556, 174);
            this.txtfecha1.Name = "txtfecha1";
            this.txtfecha1.Size = new System.Drawing.Size(212, 26);
            this.txtfecha1.TabIndex = 19;
            this.txtfecha1.Value = new System.DateTime(2024, 8, 26, 0, 21, 0, 0);
            // 
            // NuevaEvaluacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.txtfecha1);
            this.Controls.Add(this.btnconfirmar);
            this.Controls.Add(this.txttipo);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lbltipo);
            this.Controls.Add(this.lbldes);
            this.Controls.Add(this.lblnombre);
            this.DoubleBuffered = true;
            this.Name = "NuevaEvaluacion";
            this.RightToLeftLayout = true;
            this.Text = "NuevaEvaluacion";
            this.Load += new System.EventHandler(this.NuevaEvaluacion_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NuevaEvaluacion_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnconfirmar;
        private System.Windows.Forms.TextBox txttipo;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label lbltipo;
        private System.Windows.Forms.Label lbldes;
        private System.Windows.Forms.Label lblnombre;
        private System.Windows.Forms.DateTimePicker txtfecha1;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}