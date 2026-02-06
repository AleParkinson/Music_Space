using System.Drawing;

namespace Login.Profesor
{
    partial class Evaluaciones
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
            this.grdeval = new System.Windows.Forms.DataGridView();
            this.btnCalificarAlumno = new System.Windows.Forms.Button();
            this.btncargar = new System.Windows.Forms.Button();
            this.txtnota = new System.Windows.Forms.TextBox();
            this.lblvolver = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.grdeval)).BeginInit();
            this.SuspendLayout();
            // 
            // grdeval
            // 
            this.grdeval.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdeval.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdeval.Location = new System.Drawing.Point(80, 112);
            this.grdeval.Name = "grdeval";
            this.grdeval.RowHeadersWidth = 62;
            this.grdeval.RowTemplate.Height = 28;
            this.grdeval.Size = new System.Drawing.Size(628, 269);
            this.grdeval.TabIndex = 0;
            // 
            // btnCalificarAlumno
            // 
            this.btnCalificarAlumno.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnCalificarAlumno.ForeColor = System.Drawing.Color.Black;
            this.btnCalificarAlumno.Location = new System.Drawing.Point(80, 398);
            this.btnCalificarAlumno.Name = "btnCalificarAlumno";
            this.btnCalificarAlumno.Size = new System.Drawing.Size(160, 38);
            this.btnCalificarAlumno.TabIndex = 1;
            this.btnCalificarAlumno.Text = "Calificar";
            this.btnCalificarAlumno.UseVisualStyleBackColor = false;
            this.btnCalificarAlumno.Click += new System.EventHandler(this.btnCalificarAlumno_Click);
            // 
            // btncargar
            // 
            this.btncargar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btncargar.ForeColor = System.Drawing.Color.Black;
            this.btncargar.Location = new System.Drawing.Point(80, 398);
            this.btncargar.Name = "btncargar";
            this.btncargar.Size = new System.Drawing.Size(160, 38);
            this.btncargar.TabIndex = 2;
            this.btncargar.Text = "Cargar Nota";
            this.btncargar.UseVisualStyleBackColor = false;
            this.btncargar.Click += new System.EventHandler(this.btncargar_Click);
            // 
            // txtnota
            // 
            this.txtnota.Location = new System.Drawing.Point(246, 412);
            this.txtnota.Name = "txtnota";
            this.txtnota.Size = new System.Drawing.Size(67, 26);
            this.txtnota.TabIndex = 3;
            // 
            // lblvolver
            // 
            this.lblvolver.AutoSize = true;
            this.lblvolver.BackColor = System.Drawing.Color.Transparent;
            this.lblvolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblvolver.ForeColor = System.Drawing.Color.White;
            this.lblvolver.Location = new System.Drawing.Point(670, 408);
            this.lblvolver.Name = "lblvolver";
            this.lblvolver.Size = new System.Drawing.Size(108, 22);
            this.lblvolver.TabIndex = 4;
            this.lblvolver.Text = "Volver Atras";
            this.lblvolver.Click += new System.EventHandler(this.lblvolver_Click);
            // 
            // Evaluaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblvolver);
            this.Controls.Add(this.txtnota);
            this.Controls.Add(this.btncargar);
            this.Controls.Add(this.btnCalificarAlumno);
            this.Controls.Add(this.grdeval);
            this.Name = "Evaluaciones";
            this.Text = "Evaluaciones";
            this.Load += new System.EventHandler(this.Evaluaciones_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Evaluaciones_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grdeval)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView grdeval;
        private System.Windows.Forms.Button btnCalificarAlumno;
        private System.Windows.Forms.Button btncargar;
        private System.Windows.Forms.TextBox txtnota;
        private System.Windows.Forms.Label lblvolver;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}