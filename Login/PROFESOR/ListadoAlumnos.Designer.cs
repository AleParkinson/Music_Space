using System.Drawing;

namespace Login.Profesor
{
    partial class ListadoAlumnos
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
            this.grdalumnos = new System.Windows.Forms.DataGridView();
            this.btnEvaluaciones = new System.Windows.Forms.Button();
            this.lblvolver = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.grdalumnos)).BeginInit();
            this.SuspendLayout();
            // 
            // grdalumnos
            // 
            this.grdalumnos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdalumnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdalumnos.Location = new System.Drawing.Point(159, 112);
            this.grdalumnos.Name = "grdalumnos";
            this.grdalumnos.RowHeadersWidth = 62;
            this.grdalumnos.RowTemplate.Height = 28;
            this.grdalumnos.Size = new System.Drawing.Size(574, 271);
            this.grdalumnos.TabIndex = 0;
            // 
            // btnEvaluaciones
            // 
            this.btnEvaluaciones.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnEvaluaciones.Location = new System.Drawing.Point(486, 402);
            this.btnEvaluaciones.Name = "btnEvaluaciones";
            this.btnEvaluaciones.Size = new System.Drawing.Size(248, 37);
            this.btnEvaluaciones.TabIndex = 1;
            this.btnEvaluaciones.Text = "button1";
            this.btnEvaluaciones.UseVisualStyleBackColor = false;
            this.btnEvaluaciones.Click += new System.EventHandler(this.btnEvaluaciones_Click);
            // 
            // lblvolver
            // 
            this.lblvolver.AutoSize = true;
            this.lblvolver.BackColor = System.Drawing.Color.Transparent;
            this.lblvolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblvolver.ForeColor = System.Drawing.Color.White;
            this.lblvolver.Location = new System.Drawing.Point(12, 409);
            this.lblvolver.Name = "lblvolver";
            this.lblvolver.Size = new System.Drawing.Size(108, 22);
            this.lblvolver.TabIndex = 4;
            this.lblvolver.Text = "Volver Atras";
            this.lblvolver.Click += new System.EventHandler(this.lblvolver_Click);
            // 
            // ListadoAlumnos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblvolver);
            this.Controls.Add(this.btnEvaluaciones);
            this.Controls.Add(this.grdalumnos);
            this.Name = "ListadoAlumnos";
            this.Text = "ListadoAlumnos";
            this.Load += new System.EventHandler(this.ListadoAlumnos_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListadoAlumnos_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grdalumnos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView grdalumnos;
        private System.Windows.Forms.Button btnEvaluaciones;
        private System.Windows.Forms.Label lblvolver;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}