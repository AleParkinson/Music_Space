namespace Login.ADMINISTRADOR
{
    partial class ADMINISTRADOR1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ADMINISTRADOR1));
            this.btnfamilia = new System.Windows.Forms.Button();
            this.btnPatente = new System.Windows.Forms.Button();
            this.btnuser = new System.Windows.Forms.Button();
            this.btncambios = new System.Windows.Forms.Button();
            this.lblactualizar = new System.Windows.Forms.Label();
            this.txtdni = new System.Windows.Forms.TextBox();
            this.txtfecha = new System.Windows.Forms.TextBox();
            this.txtdire = new System.Windows.Forms.TextBox();
            this.txtcorreo = new System.Windows.Forms.TextBox();
            this.txtnumlegajo = new System.Windows.Forms.TextBox();
            this.txtapellido = new System.Windows.Forms.TextBox();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.grdcursos = new System.Windows.Forms.DataGridView();
            this.lblperfiles = new System.Windows.Forms.Label();
            this.lblmiperfil = new System.Windows.Forms.Label();
            this.lblseguridad = new System.Windows.Forms.Label();
            this.btnbackup = new System.Windows.Forms.Button();
            this.btnrestore = new System.Windows.Forms.Button();
            this.btnbitacora = new System.Windows.Forms.Button();
            this.lblcerrar = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.grdcursos)).BeginInit();
            this.SuspendLayout();
            // 
            // btnfamilia
            // 
            this.btnfamilia.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnfamilia.Location = new System.Drawing.Point(350, 320);
            this.btnfamilia.Name = "btnfamilia";
            this.btnfamilia.Size = new System.Drawing.Size(304, 71);
            this.btnfamilia.TabIndex = 40;
            this.btnfamilia.Text = "Gestionar Material";
            this.btnfamilia.UseVisualStyleBackColor = false;
            this.btnfamilia.Click += new System.EventHandler(this.btnfamilia_Click);
            // 
            // btnPatente
            // 
            this.btnPatente.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnPatente.Location = new System.Drawing.Point(350, 245);
            this.btnPatente.Name = "btnPatente";
            this.btnPatente.Size = new System.Drawing.Size(304, 71);
            this.btnPatente.TabIndex = 39;
            this.btnPatente.Text = "Gestionar  Evaluaciones";
            this.btnPatente.UseVisualStyleBackColor = false;
            this.btnPatente.Click += new System.EventHandler(this.btnPatente_Click);
            // 
            // btnuser
            // 
            this.btnuser.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnuser.Location = new System.Drawing.Point(350, 169);
            this.btnuser.Name = "btnuser";
            this.btnuser.Size = new System.Drawing.Size(304, 71);
            this.btnuser.TabIndex = 38;
            this.btnuser.Text = "Usuarios";
            this.btnuser.UseVisualStyleBackColor = false;
            this.btnuser.Click += new System.EventHandler(this.btnuser_Click);
            // 
            // btncambios
            // 
            this.btncambios.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btncambios.BackgroundImage")));
            this.btncambios.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btncambios.Location = new System.Drawing.Point(768, 415);
            this.btncambios.Name = "btncambios";
            this.btncambios.Size = new System.Drawing.Size(33, 34);
            this.btncambios.TabIndex = 37;
            this.btncambios.UseVisualStyleBackColor = true;
            this.btncambios.Click += new System.EventHandler(this.btncambios_Click);
            // 
            // lblactualizar
            // 
            this.lblactualizar.AutoSize = true;
            this.lblactualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblactualizar.Font = new System.Drawing.Font("Segoe UI Emoji", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblactualizar.Location = new System.Drawing.Point(213, 422);
            this.lblactualizar.Name = "lblactualizar";
            this.lblactualizar.Size = new System.Drawing.Size(118, 21);
            this.lblactualizar.TabIndex = 36;
            this.lblactualizar.Text = "Actualizar Perfil";
            this.lblactualizar.Click += new System.EventHandler(this.lblactualizar_Click);
            // 
            // txtdni
            // 
            this.txtdni.Location = new System.Drawing.Point(508, 380);
            this.txtdni.Name = "txtdni";
            this.txtdni.Size = new System.Drawing.Size(235, 26);
            this.txtdni.TabIndex = 35;
            this.txtdni.TextChanged += new System.EventHandler(this.txtdni_TextChanged);
            // 
            // txtfecha
            // 
            this.txtfecha.Location = new System.Drawing.Point(508, 348);
            this.txtfecha.Name = "txtfecha";
            this.txtfecha.Size = new System.Drawing.Size(235, 26);
            this.txtfecha.TabIndex = 34;
            this.txtfecha.TextChanged += new System.EventHandler(this.txtfecha_TextChanged);
            // 
            // txtdire
            // 
            this.txtdire.Location = new System.Drawing.Point(508, 315);
            this.txtdire.Name = "txtdire";
            this.txtdire.Size = new System.Drawing.Size(235, 26);
            this.txtdire.TabIndex = 33;
            this.txtdire.TextChanged += new System.EventHandler(this.txtdire_TextChanged);
            // 
            // txtcorreo
            // 
            this.txtcorreo.Location = new System.Drawing.Point(508, 285);
            this.txtcorreo.Name = "txtcorreo";
            this.txtcorreo.Size = new System.Drawing.Size(235, 26);
            this.txtcorreo.TabIndex = 32;
            this.txtcorreo.TextChanged += new System.EventHandler(this.txtcorreo_TextChanged);
            // 
            // txtnumlegajo
            // 
            this.txtnumlegajo.Location = new System.Drawing.Point(508, 252);
            this.txtnumlegajo.Name = "txtnumlegajo";
            this.txtnumlegajo.Size = new System.Drawing.Size(235, 26);
            this.txtnumlegajo.TabIndex = 31;
            this.txtnumlegajo.TextChanged += new System.EventHandler(this.txtnumlegajo_TextChanged);
            // 
            // txtapellido
            // 
            this.txtapellido.Location = new System.Drawing.Point(508, 220);
            this.txtapellido.Name = "txtapellido";
            this.txtapellido.Size = new System.Drawing.Size(235, 26);
            this.txtapellido.TabIndex = 30;
            this.txtapellido.TextChanged += new System.EventHandler(this.txtapellido_TextChanged);
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(508, 188);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(235, 26);
            this.txtnombre.TabIndex = 29;
            this.txtnombre.TextChanged += new System.EventHandler(this.txtnombre_TextChanged);
            // 
            // grdcursos
            // 
            this.grdcursos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdcursos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdcursos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdcursos.Location = new System.Drawing.Point(243, 108);
            this.grdcursos.Name = "grdcursos";
            this.grdcursos.RowHeadersWidth = 62;
            this.grdcursos.RowTemplate.Height = 28;
            this.grdcursos.Size = new System.Drawing.Size(544, 285);
            this.grdcursos.TabIndex = 28;
            // 
            // lblperfiles
            // 
            this.lblperfiles.AutoSize = true;
            this.lblperfiles.BackColor = System.Drawing.Color.Transparent;
            this.lblperfiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblperfiles.Location = new System.Drawing.Point(10, 178);
            this.lblperfiles.Name = "lblperfiles";
            this.lblperfiles.Size = new System.Drawing.Size(154, 55);
            this.lblperfiles.TabIndex = 27;
            this.lblperfiles.Text = "          ";
            this.lblperfiles.Click += new System.EventHandler(this.lblperfiles_Click);
            this.lblperfiles.MouseEnter += new System.EventHandler(this.lblperfiles_MouseEnter);
            this.lblperfiles.MouseLeave += new System.EventHandler(this.lblperfiles_MouseLeave);
            // 
            // lblmiperfil
            // 
            this.lblmiperfil.AutoSize = true;
            this.lblmiperfil.BackColor = System.Drawing.Color.Transparent;
            this.lblmiperfil.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmiperfil.Location = new System.Drawing.Point(10, 108);
            this.lblmiperfil.Name = "lblmiperfil";
            this.lblmiperfil.Size = new System.Drawing.Size(154, 55);
            this.lblmiperfil.TabIndex = 26;
            this.lblmiperfil.Text = "          ";
            this.lblmiperfil.Click += new System.EventHandler(this.lblmiperfil_Click);
            this.lblmiperfil.MouseEnter += new System.EventHandler(this.lblmiperfil_MouseEnter);
            this.lblmiperfil.MouseLeave += new System.EventHandler(this.lblmiperfil_MouseLeave);
            // 
            // lblseguridad
            // 
            this.lblseguridad.AutoSize = true;
            this.lblseguridad.BackColor = System.Drawing.Color.Transparent;
            this.lblseguridad.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblseguridad.Location = new System.Drawing.Point(10, 245);
            this.lblseguridad.Name = "lblseguridad";
            this.lblseguridad.Size = new System.Drawing.Size(154, 55);
            this.lblseguridad.TabIndex = 41;
            this.lblseguridad.Text = "          ";
            this.lblseguridad.Click += new System.EventHandler(this.lblseguridad_Click);
            this.lblseguridad.MouseEnter += new System.EventHandler(this.lblseguridad_MouseEnter);
            this.lblseguridad.MouseLeave += new System.EventHandler(this.lblseguridad_MouseLeave);
            // 
            // btnbackup
            // 
            this.btnbackup.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnbackup.Location = new System.Drawing.Point(350, 320);
            this.btnbackup.Name = "btnbackup";
            this.btnbackup.Size = new System.Drawing.Size(304, 71);
            this.btnbackup.TabIndex = 42;
            this.btnbackup.Text = "Backup";
            this.btnbackup.UseVisualStyleBackColor = false;
            this.btnbackup.Click += new System.EventHandler(this.btnbackup_Click);
            // 
            // btnrestore
            // 
            this.btnrestore.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnrestore.Location = new System.Drawing.Point(350, 245);
            this.btnrestore.Name = "btnrestore";
            this.btnrestore.Size = new System.Drawing.Size(304, 71);
            this.btnrestore.TabIndex = 43;
            this.btnrestore.Text = "Restore";
            this.btnrestore.UseVisualStyleBackColor = false;
            this.btnrestore.Click += new System.EventHandler(this.btnrestore_Click);
            // 
            // btnbitacora
            // 
            this.btnbitacora.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnbitacora.Location = new System.Drawing.Point(350, 169);
            this.btnbitacora.Name = "btnbitacora";
            this.btnbitacora.Size = new System.Drawing.Size(304, 71);
            this.btnbitacora.TabIndex = 44;
            this.btnbitacora.Text = "Bitacora";
            this.btnbitacora.UseVisualStyleBackColor = false;
            this.btnbitacora.Click += new System.EventHandler(this.btnbitacora_Click);
            // 
            // lblcerrar
            // 
            this.lblcerrar.AutoSize = true;
            this.lblcerrar.Location = new System.Drawing.Point(682, 28);
            this.lblcerrar.Name = "lblcerrar";
            this.lblcerrar.Size = new System.Drawing.Size(106, 20);
            this.lblcerrar.TabIndex = 45;
            this.lblcerrar.Text = "Cerrar Sesion";
            this.lblcerrar.Click += new System.EventHandler(this.lblcerrar_Click);
            // 
            // ADMINISTRADOR1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblcerrar);
            this.Controls.Add(this.btnbitacora);
            this.Controls.Add(this.btnrestore);
            this.Controls.Add(this.btnbackup);
            this.Controls.Add(this.lblseguridad);
            this.Controls.Add(this.btnfamilia);
            this.Controls.Add(this.btnPatente);
            this.Controls.Add(this.btnuser);
            this.Controls.Add(this.btncambios);
            this.Controls.Add(this.lblactualizar);
            this.Controls.Add(this.txtdni);
            this.Controls.Add(this.txtfecha);
            this.Controls.Add(this.txtdire);
            this.Controls.Add(this.txtcorreo);
            this.Controls.Add(this.txtnumlegajo);
            this.Controls.Add(this.txtapellido);
            this.Controls.Add(this.txtnombre);
            this.Controls.Add(this.grdcursos);
            this.Controls.Add(this.lblperfiles);
            this.Controls.Add(this.lblmiperfil);
            this.MaximizeBox = false;
            this.Name = "ADMINISTRADOR1";
            this.Text = "ADMINISTRADOR";
            this.Load += new System.EventHandler(this.ADMINISTRADOR1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ADMINISTRADOR1_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grdcursos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnfamilia;
        private System.Windows.Forms.Button btnPatente;
        private System.Windows.Forms.Button btnuser;
        private System.Windows.Forms.Button btncambios;
        private System.Windows.Forms.Label lblactualizar;
        private System.Windows.Forms.TextBox txtdni;
        private System.Windows.Forms.TextBox txtfecha;
        private System.Windows.Forms.TextBox txtdire;
        private System.Windows.Forms.TextBox txtcorreo;
        private System.Windows.Forms.TextBox txtnumlegajo;
        private System.Windows.Forms.TextBox txtapellido;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.DataGridView grdcursos;
        private System.Windows.Forms.Label lblperfiles;
        private System.Windows.Forms.Label lblmiperfil;
        private System.Windows.Forms.Label lblseguridad;
        private System.Windows.Forms.Button btnbackup;
        private System.Windows.Forms.Button btnrestore;
        private System.Windows.Forms.Button btnbitacora;
        private System.Windows.Forms.Label lblcerrar;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}