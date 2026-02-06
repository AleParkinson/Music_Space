namespace Login
{
    partial class LogIn
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogIn));
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.IniciarSesionlbl = new System.Windows.Forms.LinkLabel();
            this.txtcorreo = new System.Windows.Forms.TextBox();
            this.txtcontra = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbIdioma = new System.Windows.Forms.ComboBox();
            this.lblregenerarcontrasena = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(624, 348);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(83, 20);
            this.linkLabel1.TabIndex = 1;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Regístrate";
            this.linkLabel1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // IniciarSesionlbl
            // 
            this.IniciarSesionlbl.AutoSize = true;
            this.IniciarSesionlbl.BackColor = System.Drawing.Color.Transparent;
            this.IniciarSesionlbl.LinkArea = new System.Windows.Forms.LinkArea(0, 70);
            this.IniciarSesionlbl.Location = new System.Drawing.Point(519, 271);
            this.IniciarSesionlbl.Name = "IniciarSesionlbl";
            this.IniciarSesionlbl.Size = new System.Drawing.Size(163, 24);
            this.IniciarSesionlbl.TabIndex = 2;
            this.IniciarSesionlbl.TabStop = true;
            this.IniciarSesionlbl.Text = "                                    ";
            this.IniciarSesionlbl.UseCompatibleTextRendering = true;
            this.IniciarSesionlbl.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.IniciarSesionlbl_LinkClicked);
            // 
            // txtcorreo
            // 
            this.txtcorreo.Location = new System.Drawing.Point(454, 152);
            this.txtcorreo.Name = "txtcorreo";
            this.txtcorreo.Size = new System.Drawing.Size(296, 26);
            this.txtcorreo.TabIndex = 3;
            this.txtcorreo.Text = "correo electronico";
            this.txtcorreo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtcorreo.Click += new System.EventHandler(this.txtcorreo_Click);
            // 
            // txtcontra
            // 
            this.txtcontra.Location = new System.Drawing.Point(454, 212);
            this.txtcontra.Name = "txtcontra";
            this.txtcontra.PasswordChar = '*';
            this.txtcontra.Size = new System.Drawing.Size(296, 26);
            this.txtcontra.TabIndex = 4;
            this.txtcontra.Text = "contraseña";
            this.txtcontra.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtcontra.Click += new System.EventHandler(this.txtcontra_Click_1);
            this.txtcontra.TextChanged += new System.EventHandler(this.txtcontra_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(633, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Idioma";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // cmbIdioma
            // 
            this.cmbIdioma.FormattingEnabled = true;
            this.cmbIdioma.Items.AddRange(new object[] {
            "Español",
            "English"});
            this.cmbIdioma.Location = new System.Drawing.Point(696, 12);
            this.cmbIdioma.Name = "cmbIdioma";
            this.cmbIdioma.Size = new System.Drawing.Size(92, 28);
            this.cmbIdioma.TabIndex = 7;
            this.cmbIdioma.SelectedIndexChanged += new System.EventHandler(this.cmbIdioma_SelectedIndexChanged);
            // 
            // lblregenerarcontrasena
            // 
            this.lblregenerarcontrasena.AutoSize = true;
            this.lblregenerarcontrasena.BackColor = System.Drawing.Color.Transparent;
            this.lblregenerarcontrasena.Location = new System.Drawing.Point(436, 323);
            this.lblregenerarcontrasena.Name = "lblregenerarcontrasena";
            this.lblregenerarcontrasena.Size = new System.Drawing.Size(137, 20);
            this.lblregenerarcontrasena.TabIndex = 8;
            this.lblregenerarcontrasena.Text = "                                ";
            this.lblregenerarcontrasena.Click += new System.EventHandler(this.lblregenerarcontrasena_Click);
            // 
            // helpProvider1
            // 
            this.helpProvider1.HelpNamespace = "C:\\Users\\User\\Desktop\\CAMPO\\TPFINAL\\Login\\bin\\Debug\\Manual\\ManualdeAyuda.chm";
            // 
            // LogIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblregenerarcontrasena);
            this.Controls.Add(this.cmbIdioma);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtcontra);
            this.Controls.Add(this.txtcorreo);
            this.Controls.Add(this.IniciarSesionlbl);
            this.Controls.Add(this.linkLabel1);
            this.Name = "LogIn";
            this.Text = "LogIn";
            this.Load += new System.EventHandler(this.LogIn_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LogIn_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.LinkLabel IniciarSesionlbl;
        private System.Windows.Forms.TextBox txtcorreo;
        private System.Windows.Forms.TextBox txtcontra;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbIdioma;
        private System.Windows.Forms.Label lblregenerarcontrasena;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}

