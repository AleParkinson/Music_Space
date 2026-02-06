namespace Login
{
    partial class ESTUDIANTE1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ESTUDIANTE1));
            this.lblmiperfil = new System.Windows.Forms.Label();
            this.lbltuscursos = new System.Windows.Forms.Label();
            this.lblcursos = new System.Windows.Forms.Label();
            this.lblpagos = new System.Windows.Forms.Label();
            this.grdcursos = new System.Windows.Forms.DataGridView();
            this.btnInscribir = new System.Windows.Forms.Button();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.txtapellido = new System.Windows.Forms.TextBox();
            this.txtnumlegajo = new System.Windows.Forms.TextBox();
            this.txtcorreo = new System.Windows.Forms.TextBox();
            this.txtdire = new System.Windows.Forms.TextBox();
            this.txtfecha = new System.Windows.Forms.TextBox();
            this.txtdni = new System.Windows.Forms.TextBox();
            this.lblactualizar = new System.Windows.Forms.Label();
            this.lblcambios = new System.Windows.Forms.Label();
            this.btncambios = new System.Windows.Forms.Button();
            this.grdPagos = new System.Windows.Forms.DataGridView();
            this.btnpagar = new System.Windows.Forms.Button();
            this.btncontenidocurso = new System.Windows.Forms.Button();
            this.btnbaja = new System.Windows.Forms.Button();
            this.lblcerrar = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.grdcursos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdPagos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblmiperfil
            // 
            this.lblmiperfil.AutoSize = true;
            this.lblmiperfil.BackColor = System.Drawing.Color.Transparent;
            this.lblmiperfil.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmiperfil.Location = new System.Drawing.Point(6, 108);
            this.lblmiperfil.Name = "lblmiperfil";
            this.lblmiperfil.Size = new System.Drawing.Size(154, 55);
            this.lblmiperfil.TabIndex = 0;
            this.lblmiperfil.Text = "          ";
            this.lblmiperfil.Click += new System.EventHandler(this.lblmiperfil_Click);
            this.lblmiperfil.MouseEnter += new System.EventHandler(this.lblmiperfil_MouseEnter);
            this.lblmiperfil.MouseLeave += new System.EventHandler(this.lblmiperfil_MouseLeave);
            // 
            // lbltuscursos
            // 
            this.lbltuscursos.AutoSize = true;
            this.lbltuscursos.BackColor = System.Drawing.Color.Transparent;
            this.lbltuscursos.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltuscursos.Location = new System.Drawing.Point(6, 175);
            this.lbltuscursos.Name = "lbltuscursos";
            this.lbltuscursos.Size = new System.Drawing.Size(154, 55);
            this.lbltuscursos.TabIndex = 1;
            this.lbltuscursos.Text = "          ";
            this.lbltuscursos.Click += new System.EventHandler(this.lbltuscursos_Click);
            this.lbltuscursos.MouseEnter += new System.EventHandler(this.lbltuscursos_MouseEnter);
            this.lbltuscursos.MouseLeave += new System.EventHandler(this.lbltuscursos_MouseLeave);
            // 
            // lblcursos
            // 
            this.lblcursos.AutoSize = true;
            this.lblcursos.BackColor = System.Drawing.Color.Transparent;
            this.lblcursos.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcursos.Location = new System.Drawing.Point(8, 242);
            this.lblcursos.Name = "lblcursos";
            this.lblcursos.Size = new System.Drawing.Size(154, 55);
            this.lblcursos.TabIndex = 2;
            this.lblcursos.Text = "          ";
            this.lblcursos.Click += new System.EventHandler(this.lblcursos_Click);
            this.lblcursos.MouseEnter += new System.EventHandler(this.lblcursos_MouseEnter);
            this.lblcursos.MouseLeave += new System.EventHandler(this.lblcursos_MouseLeave);
            // 
            // lblpagos
            // 
            this.lblpagos.AutoSize = true;
            this.lblpagos.BackColor = System.Drawing.Color.Transparent;
            this.lblpagos.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpagos.Location = new System.Drawing.Point(6, 308);
            this.lblpagos.Name = "lblpagos";
            this.lblpagos.Size = new System.Drawing.Size(154, 55);
            this.lblpagos.TabIndex = 3;
            this.lblpagos.Text = "          ";
            this.lblpagos.Click += new System.EventHandler(this.lblpagos_Click);
            this.lblpagos.MouseEnter += new System.EventHandler(this.lblpagos_MouseEnter);
            this.lblpagos.MouseLeave += new System.EventHandler(this.lblpagos_MouseLeave);
            // 
            // grdcursos
            // 
            this.grdcursos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdcursos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdcursos.Location = new System.Drawing.Point(208, 91);
            this.grdcursos.Name = "grdcursos";
            this.grdcursos.RowHeadersWidth = 62;
            this.grdcursos.RowTemplate.Height = 28;
            this.grdcursos.Size = new System.Drawing.Size(560, 295);
            this.grdcursos.TabIndex = 4;
            this.grdcursos.Visible = false;
            // 
            // btnInscribir
            // 
            this.btnInscribir.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnInscribir.Location = new System.Drawing.Point(645, 391);
            this.btnInscribir.Name = "btnInscribir";
            this.btnInscribir.Size = new System.Drawing.Size(148, 49);
            this.btnInscribir.TabIndex = 5;
            this.btnInscribir.Text = "Inscribir Curso";
            this.btnInscribir.UseVisualStyleBackColor = false;
            this.btnInscribir.Click += new System.EventHandler(this.btnInscribir_Click);
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(522, 188);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(235, 26);
            this.txtnombre.TabIndex = 6;
            this.txtnombre.TextChanged += new System.EventHandler(this.txtnombre_TextChanged);
            // 
            // txtapellido
            // 
            this.txtapellido.Location = new System.Drawing.Point(522, 220);
            this.txtapellido.Name = "txtapellido";
            this.txtapellido.Size = new System.Drawing.Size(235, 26);
            this.txtapellido.TabIndex = 7;
            this.txtapellido.TextChanged += new System.EventHandler(this.txtapellido_TextChanged);
            // 
            // txtnumlegajo
            // 
            this.txtnumlegajo.Location = new System.Drawing.Point(522, 252);
            this.txtnumlegajo.Name = "txtnumlegajo";
            this.txtnumlegajo.Size = new System.Drawing.Size(235, 26);
            this.txtnumlegajo.TabIndex = 8;
            this.txtnumlegajo.TextChanged += new System.EventHandler(this.txtnumlegajo_TextChanged);
            // 
            // txtcorreo
            // 
            this.txtcorreo.Location = new System.Drawing.Point(522, 285);
            this.txtcorreo.Name = "txtcorreo";
            this.txtcorreo.Size = new System.Drawing.Size(235, 26);
            this.txtcorreo.TabIndex = 9;
            this.txtcorreo.TextChanged += new System.EventHandler(this.txtcorreo_TextChanged);
            // 
            // txtdire
            // 
            this.txtdire.Location = new System.Drawing.Point(522, 315);
            this.txtdire.Name = "txtdire";
            this.txtdire.Size = new System.Drawing.Size(235, 26);
            this.txtdire.TabIndex = 10;
            this.txtdire.TextChanged += new System.EventHandler(this.txtdire_TextChanged);
            // 
            // txtfecha
            // 
            this.txtfecha.Location = new System.Drawing.Point(522, 348);
            this.txtfecha.Name = "txtfecha";
            this.txtfecha.Size = new System.Drawing.Size(235, 26);
            this.txtfecha.TabIndex = 11;
            this.txtfecha.TextChanged += new System.EventHandler(this.txtfecha_TextChanged);
            // 
            // txtdni
            // 
            this.txtdni.Location = new System.Drawing.Point(522, 380);
            this.txtdni.Name = "txtdni";
            this.txtdni.Size = new System.Drawing.Size(235, 26);
            this.txtdni.TabIndex = 12;
            this.txtdni.TextChanged += new System.EventHandler(this.txtdni_TextChanged);
            // 
            // lblactualizar
            // 
            this.lblactualizar.AutoSize = true;
            this.lblactualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblactualizar.Font = new System.Drawing.Font("Segoe UI Emoji", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblactualizar.Location = new System.Drawing.Point(254, 422);
            this.lblactualizar.Name = "lblactualizar";
            this.lblactualizar.Size = new System.Drawing.Size(118, 21);
            this.lblactualizar.TabIndex = 13;
            this.lblactualizar.Text = "Actualizar Perfil";
            this.lblactualizar.Click += new System.EventHandler(this.lblactualizar_Click);
            // 
            // lblcambios
            // 
            this.lblcambios.AutoSize = true;
            this.lblcambios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblcambios.Font = new System.Drawing.Font("Segoe UI Emoji", 7F);
            this.lblcambios.Image = ((System.Drawing.Image)(resources.GetObject("lblcambios.Image")));
            this.lblcambios.Location = new System.Drawing.Point(657, 420);
            this.lblcambios.Name = "lblcambios";
            this.lblcambios.Size = new System.Drawing.Size(0, 19);
            this.lblcambios.TabIndex = 15;
            // 
            // btncambios
            // 
            this.btncambios.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btncambios.BackgroundImage")));
            this.btncambios.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btncambios.Location = new System.Drawing.Point(760, 415);
            this.btncambios.Name = "btncambios";
            this.btncambios.Size = new System.Drawing.Size(33, 34);
            this.btncambios.TabIndex = 16;
            this.btncambios.UseVisualStyleBackColor = true;
            this.btncambios.Click += new System.EventHandler(this.btncambios_Click);
            // 
            // grdPagos
            // 
            this.grdPagos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdPagos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdPagos.Location = new System.Drawing.Point(210, 91);
            this.grdPagos.Name = "grdPagos";
            this.grdPagos.RowHeadersWidth = 62;
            this.grdPagos.RowTemplate.Height = 28;
            this.grdPagos.Size = new System.Drawing.Size(560, 295);
            this.grdPagos.TabIndex = 17;
            // 
            // btnpagar
            // 
            this.btnpagar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnpagar.Location = new System.Drawing.Point(645, 392);
            this.btnpagar.Name = "btnpagar";
            this.btnpagar.Size = new System.Drawing.Size(148, 49);
            this.btnpagar.TabIndex = 18;
            this.btnpagar.Text = "Pagar Curso";
            this.btnpagar.UseVisualStyleBackColor = false;
            this.btnpagar.Click += new System.EventHandler(this.btnpagar_Click);
            // 
            // btncontenidocurso
            // 
            this.btncontenidocurso.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btncontenidocurso.Location = new System.Drawing.Point(210, 391);
            this.btncontenidocurso.Name = "btncontenidocurso";
            this.btncontenidocurso.Size = new System.Drawing.Size(176, 49);
            this.btncontenidocurso.TabIndex = 19;
            this.btncontenidocurso.Text = "Ver Contenido Curso";
            this.btncontenidocurso.UseVisualStyleBackColor = false;
            this.btncontenidocurso.Click += new System.EventHandler(this.btncontenidocurso_Click);
            // 
            // btnbaja
            // 
            this.btnbaja.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnbaja.Location = new System.Drawing.Point(428, 391);
            this.btnbaja.Name = "btnbaja";
            this.btnbaja.Size = new System.Drawing.Size(148, 49);
            this.btnbaja.TabIndex = 20;
            this.btnbaja.Text = "Dar de Baja";
            this.btnbaja.UseVisualStyleBackColor = false;
            this.btnbaja.Click += new System.EventHandler(this.btnbaja_Click);
            // 
            // lblcerrar
            // 
            this.lblcerrar.AutoSize = true;
            this.lblcerrar.Location = new System.Drawing.Point(682, 23);
            this.lblcerrar.Name = "lblcerrar";
            this.lblcerrar.Size = new System.Drawing.Size(106, 20);
            this.lblcerrar.TabIndex = 46;
            this.lblcerrar.Text = "Cerrar Sesion";
            this.lblcerrar.Click += new System.EventHandler(this.lblcerrar_Click);
            // 
            // ESTUDIANTE1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblcerrar);
            this.Controls.Add(this.btnbaja);
            this.Controls.Add(this.btncontenidocurso);
            this.Controls.Add(this.btnpagar);
            this.Controls.Add(this.grdPagos);
            this.Controls.Add(this.btncambios);
            this.Controls.Add(this.lblcambios);
            this.Controls.Add(this.lblactualizar);
            this.Controls.Add(this.txtdni);
            this.Controls.Add(this.txtfecha);
            this.Controls.Add(this.txtdire);
            this.Controls.Add(this.txtcorreo);
            this.Controls.Add(this.txtnumlegajo);
            this.Controls.Add(this.txtapellido);
            this.Controls.Add(this.txtnombre);
            this.Controls.Add(this.btnInscribir);
            this.Controls.Add(this.grdcursos);
            this.Controls.Add(this.lblpagos);
            this.Controls.Add(this.lblcursos);
            this.Controls.Add(this.lbltuscursos);
            this.Controls.Add(this.lblmiperfil);
            this.DoubleBuffered = true;
            this.Name = "ESTUDIANTE1";
            this.Text = "ESTUDIANTE1";
            this.Load += new System.EventHandler(this.ESTUDIANTE1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ESTUDIANTE1_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grdcursos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdPagos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblmiperfil;
        private System.Windows.Forms.Label lbltuscursos;
        private System.Windows.Forms.Label lblcursos;
        private System.Windows.Forms.Label lblpagos;
        private System.Windows.Forms.DataGridView grdcursos;
        private System.Windows.Forms.Button btnInscribir;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.TextBox txtapellido;
        private System.Windows.Forms.TextBox txtnumlegajo;
        private System.Windows.Forms.TextBox txtcorreo;
        private System.Windows.Forms.TextBox txtdire;
        private System.Windows.Forms.TextBox txtfecha;
        private System.Windows.Forms.TextBox txtdni;
        private System.Windows.Forms.Label lblactualizar;
        private System.Windows.Forms.Label lblcambios;
        private System.Windows.Forms.Button btncambios;
        private System.Windows.Forms.DataGridView grdPagos;
        private System.Windows.Forms.Button btnpagar;
        private System.Windows.Forms.Button btncontenidocurso;
        private System.Windows.Forms.Button btnbaja;
        private System.Windows.Forms.Label lblcerrar;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}