namespace Login.Profesor1
{
    partial class GestionEvaluacionescurso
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
            this.btnmodificar = new System.Windows.Forms.Button();
            this.btnAnadir = new System.Windows.Forms.Button();
            this.grdeval = new System.Windows.Forms.DataGridView();
            this.lblvolver = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.grdeval)).BeginInit();
            this.SuspendLayout();
            // 
            // btnmodificar
            // 
            this.btnmodificar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnmodificar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnmodificar.Location = new System.Drawing.Point(384, 398);
            this.btnmodificar.Name = "btnmodificar";
            this.btnmodificar.Size = new System.Drawing.Size(160, 38);
            this.btnmodificar.TabIndex = 7;
            this.btnmodificar.Text = "Modificar";
            this.btnmodificar.UseVisualStyleBackColor = false;
            this.btnmodificar.Click += new System.EventHandler(this.btnmodificar_Click);
            // 
            // btnAnadir
            // 
            this.btnAnadir.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAnadir.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAnadir.Location = new System.Drawing.Point(564, 398);
            this.btnAnadir.Name = "btnAnadir";
            this.btnAnadir.Size = new System.Drawing.Size(160, 38);
            this.btnAnadir.TabIndex = 6;
            this.btnAnadir.Text = "anadir";
            this.btnAnadir.UseVisualStyleBackColor = false;
            this.btnAnadir.Click += new System.EventHandler(this.btnAnadir_Click);
            // 
            // grdeval
            // 
            this.grdeval.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdeval.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdeval.Location = new System.Drawing.Point(183, 125);
            this.grdeval.Name = "grdeval";
            this.grdeval.RowHeadersWidth = 62;
            this.grdeval.RowTemplate.Height = 28;
            this.grdeval.Size = new System.Drawing.Size(542, 268);
            this.grdeval.TabIndex = 4;
            // 
            // lblvolver
            // 
            this.lblvolver.AutoSize = true;
            this.lblvolver.BackColor = System.Drawing.Color.Transparent;
            this.lblvolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblvolver.ForeColor = System.Drawing.Color.White;
            this.lblvolver.Location = new System.Drawing.Point(28, 406);
            this.lblvolver.Name = "lblvolver";
            this.lblvolver.Size = new System.Drawing.Size(108, 22);
            this.lblvolver.TabIndex = 8;
            this.lblvolver.Text = "Volver Atras";
            this.lblvolver.Click += new System.EventHandler(this.lblvolver_Click);
            // 
            // GestionEvaluacionescurso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblvolver);
            this.Controls.Add(this.btnmodificar);
            this.Controls.Add(this.btnAnadir);
            this.Controls.Add(this.grdeval);
            this.Name = "GestionEvaluacionescurso";
            this.Text = "GestionEvaluacionescurso";
            this.Load += new System.EventHandler(this.GestionEvaluacionescurso_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GestionEvaluacionescurso_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grdeval)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnmodificar;
        private System.Windows.Forms.Button btnAnadir;
        private System.Windows.Forms.DataGridView grdeval;
        private System.Windows.Forms.Label lblvolver;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}