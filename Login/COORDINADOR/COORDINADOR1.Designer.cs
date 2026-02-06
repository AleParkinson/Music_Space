namespace Login.COORDINADOR
{
    partial class COORDINADOR1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(COORDINADOR1));
            this.btnContenidoCurso = new System.Windows.Forms.Button();
            this.btnProfesores = new System.Windows.Forms.Button();
            this.btncambios = new System.Windows.Forms.Button();
            this.lblactualizar = new System.Windows.Forms.Label();
            this.txtdni = new System.Windows.Forms.TextBox();
            this.txtfecha = new System.Windows.Forms.TextBox();
            this.txtdire = new System.Windows.Forms.TextBox();
            this.txtcorreo = new System.Windows.Forms.TextBox();
            this.txtapellido = new System.Windows.Forms.TextBox();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.grdcursos = new System.Windows.Forms.DataGridView();
            this.lblcursos = new System.Windows.Forms.Label();
            this.lblmiperfil = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grdProfes = new System.Windows.Forms.DataGridView();
            this.btneditar = new System.Windows.Forms.Button();
            this.btnagregar = new System.Windows.Forms.Button();
            this.btneliminar = new System.Windows.Forms.Button();
            this.lblcerrar = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.grdcursos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdProfes)).BeginInit();
            this.SuspendLayout();
            // 
            // btnContenidoCurso
            // 
            this.btnContenidoCurso.AutoSize = true;
            this.btnContenidoCurso.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnContenidoCurso.Location = new System.Drawing.Point(560, 395);
            this.btnContenidoCurso.Name = "btnContenidoCurso";
            this.btnContenidoCurso.Size = new System.Drawing.Size(224, 45);
            this.btnContenidoCurso.TabIndex = 40;
            this.btnContenidoCurso.Text = "Gestionar Contenido Curso";
            this.btnContenidoCurso.UseVisualStyleBackColor = false;
            this.btnContenidoCurso.Click += new System.EventHandler(this.btnContenidoCurso_Click);
            // 
            // btnProfesores
            // 
            this.btnProfesores.AutoSize = true;
            this.btnProfesores.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnProfesores.Location = new System.Drawing.Point(202, 392);
            this.btnProfesores.Name = "btnProfesores";
            this.btnProfesores.Size = new System.Drawing.Size(177, 45);
            this.btnProfesores.TabIndex = 38;
            this.btnProfesores.Text = "Profesores";
            this.btnProfesores.UseVisualStyleBackColor = false;
            this.btnProfesores.Click += new System.EventHandler(this.btnProfesores_Click);
            // 
            // btncambios
            // 
            this.btncambios.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btncambios.BackgroundImage")));
            this.btncambios.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btncambios.Location = new System.Drawing.Point(765, 412);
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
            this.lblactualizar.Location = new System.Drawing.Point(210, 418);
            this.lblactualizar.Name = "lblactualizar";
            this.lblactualizar.Size = new System.Drawing.Size(118, 21);
            this.lblactualizar.TabIndex = 36;
            this.lblactualizar.Text = "Actualizar Perfil";
            this.lblactualizar.Click += new System.EventHandler(this.lblactualizar_Click);
            // 
            // txtdni
            // 
            this.txtdni.Location = new System.Drawing.Point(506, 377);
            this.txtdni.Name = "txtdni";
            this.txtdni.Size = new System.Drawing.Size(235, 26);
            this.txtdni.TabIndex = 35;
            this.txtdni.TextChanged += new System.EventHandler(this.txtdni_TextChanged);
            // 
            // txtfecha
            // 
            this.txtfecha.Location = new System.Drawing.Point(506, 345);
            this.txtfecha.Name = "txtfecha";
            this.txtfecha.Size = new System.Drawing.Size(235, 26);
            this.txtfecha.TabIndex = 34;
            this.txtfecha.TextChanged += new System.EventHandler(this.txtfecha_TextChanged);
            // 
            // txtdire
            // 
            this.txtdire.Location = new System.Drawing.Point(506, 312);
            this.txtdire.Name = "txtdire";
            this.txtdire.Size = new System.Drawing.Size(235, 26);
            this.txtdire.TabIndex = 33;
            this.txtdire.TextChanged += new System.EventHandler(this.txtdire_TextChanged);
            // 
            // txtcorreo
            // 
            this.txtcorreo.Location = new System.Drawing.Point(506, 282);
            this.txtcorreo.Name = "txtcorreo";
            this.txtcorreo.Size = new System.Drawing.Size(235, 26);
            this.txtcorreo.TabIndex = 32;
            this.txtcorreo.TextChanged += new System.EventHandler(this.txtcorreo_TextChanged);
            // 
            // txtapellido
            // 
            this.txtapellido.Location = new System.Drawing.Point(506, 249);
            this.txtapellido.Name = "txtapellido";
            this.txtapellido.Size = new System.Drawing.Size(235, 26);
            this.txtapellido.TabIndex = 31;
            this.txtapellido.TextChanged += new System.EventHandler(this.txtapellido_TextChanged);
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(506, 185);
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
            this.grdcursos.Location = new System.Drawing.Point(214, 88);
            this.grdcursos.Name = "grdcursos";
            this.grdcursos.RowHeadersWidth = 62;
            this.grdcursos.RowTemplate.Height = 28;
            this.grdcursos.Size = new System.Drawing.Size(544, 285);
            this.grdcursos.TabIndex = 28;
            // 
            // lblcursos
            // 
            this.lblcursos.AutoSize = true;
            this.lblcursos.BackColor = System.Drawing.Color.Transparent;
            this.lblcursos.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcursos.Location = new System.Drawing.Point(8, 175);
            this.lblcursos.Name = "lblcursos";
            this.lblcursos.Size = new System.Drawing.Size(154, 55);
            this.lblcursos.TabIndex = 27;
            this.lblcursos.Text = "          ";
            this.lblcursos.Click += new System.EventHandler(this.lblcursos_Click);
            this.lblcursos.MouseEnter += new System.EventHandler(this.lblcursos_MouseEnter);
            this.lblcursos.MouseLeave += new System.EventHandler(this.lblcursos_MouseLeave);
            // 
            // lblmiperfil
            // 
            this.lblmiperfil.AutoSize = true;
            this.lblmiperfil.BackColor = System.Drawing.Color.Transparent;
            this.lblmiperfil.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmiperfil.Location = new System.Drawing.Point(8, 105);
            this.lblmiperfil.Name = "lblmiperfil";
            this.lblmiperfil.Size = new System.Drawing.Size(154, 55);
            this.lblmiperfil.TabIndex = 26;
            this.lblmiperfil.Text = "          ";
            this.lblmiperfil.Click += new System.EventHandler(this.lblmiperfil_Click);
            this.lblmiperfil.MouseEnter += new System.EventHandler(this.lblmiperfil_MouseEnter);
            this.lblmiperfil.MouseLeave += new System.EventHandler(this.lblmiperfil_MouseLeave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 245);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 55);
            this.label1.TabIndex = 41;
            this.label1.Text = "          ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            this.label1.MouseEnter += new System.EventHandler(this.label1_MouseEnter);
            this.label1.MouseLeave += new System.EventHandler(this.label1_MouseLeave);
            // 
            // grdProfes
            // 
            this.grdProfes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdProfes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdProfes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdProfes.Location = new System.Drawing.Point(214, 88);
            this.grdProfes.Name = "grdProfes";
            this.grdProfes.RowHeadersWidth = 62;
            this.grdProfes.RowTemplate.Height = 28;
            this.grdProfes.Size = new System.Drawing.Size(544, 285);
            this.grdProfes.TabIndex = 42;
            // 
            // btneditar
            // 
            this.btneditar.AutoSize = true;
            this.btneditar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btneditar.Location = new System.Drawing.Point(202, 392);
            this.btneditar.Name = "btneditar";
            this.btneditar.Size = new System.Drawing.Size(177, 45);
            this.btneditar.TabIndex = 43;
            this.btneditar.Text = "Editar";
            this.btneditar.UseVisualStyleBackColor = false;
            this.btneditar.Click += new System.EventHandler(this.btneditar_Click);
            // 
            // btnagregar
            // 
            this.btnagregar.AutoSize = true;
            this.btnagregar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnagregar.Location = new System.Drawing.Point(394, 394);
            this.btnagregar.Name = "btnagregar";
            this.btnagregar.Size = new System.Drawing.Size(177, 45);
            this.btnagregar.TabIndex = 44;
            this.btnagregar.Text = "Editar";
            this.btnagregar.UseVisualStyleBackColor = false;
            this.btnagregar.Click += new System.EventHandler(this.btnagregar_Click);
            // 
            // btneliminar
            // 
            this.btneliminar.AutoSize = true;
            this.btneliminar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btneliminar.Location = new System.Drawing.Point(582, 394);
            this.btneliminar.Name = "btneliminar";
            this.btneliminar.Size = new System.Drawing.Size(177, 45);
            this.btneliminar.TabIndex = 45;
            this.btneliminar.Text = "Editar";
            this.btneliminar.UseVisualStyleBackColor = false;
            this.btneliminar.Click += new System.EventHandler(this.btneliminar_Click);
            // 
            // lblcerrar
            // 
            this.lblcerrar.AutoSize = true;
            this.lblcerrar.Location = new System.Drawing.Point(676, 25);
            this.lblcerrar.Name = "lblcerrar";
            this.lblcerrar.Size = new System.Drawing.Size(106, 20);
            this.lblcerrar.TabIndex = 46;
            this.lblcerrar.Text = "Cerrar Sesion";
            this.lblcerrar.Click += new System.EventHandler(this.lblcerrar_Click);
            // 
            // COORDINADOR1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblcerrar);
            this.Controls.Add(this.btneliminar);
            this.Controls.Add(this.btnagregar);
            this.Controls.Add(this.btneditar);
            this.Controls.Add(this.grdProfes);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnContenidoCurso);
            this.Controls.Add(this.btnProfesores);
            this.Controls.Add(this.btncambios);
            this.Controls.Add(this.lblactualizar);
            this.Controls.Add(this.txtdni);
            this.Controls.Add(this.txtfecha);
            this.Controls.Add(this.txtdire);
            this.Controls.Add(this.txtcorreo);
            this.Controls.Add(this.txtapellido);
            this.Controls.Add(this.txtnombre);
            this.Controls.Add(this.grdcursos);
            this.Controls.Add(this.lblcursos);
            this.Controls.Add(this.lblmiperfil);
            this.Name = "COORDINADOR1";
            this.Text = "COORDINADOR1";
            this.Load += new System.EventHandler(this.COORDINADOR1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.COORDINADOR1_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grdcursos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdProfes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnContenidoCurso;
        private System.Windows.Forms.Button btnProfesores;
        private System.Windows.Forms.Button btncambios;
        private System.Windows.Forms.Label lblactualizar;
        private System.Windows.Forms.TextBox txtdni;
        private System.Windows.Forms.TextBox txtfecha;
        private System.Windows.Forms.TextBox txtdire;
        private System.Windows.Forms.TextBox txtcorreo;
        private System.Windows.Forms.TextBox txtapellido;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.DataGridView grdcursos;
        private System.Windows.Forms.Label lblcursos;
        private System.Windows.Forms.Label lblmiperfil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView grdProfes;
        private System.Windows.Forms.Button btneditar;
        private System.Windows.Forms.Button btnagregar;
        private System.Windows.Forms.Button btneliminar;
        private System.Windows.Forms.Label lblcerrar;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}