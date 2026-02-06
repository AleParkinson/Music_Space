namespace Login
{
    partial class Material1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Material1));
            this.grdcursos = new System.Windows.Forms.DataGridView();
            this.lblatras = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.grdcursos)).BeginInit();
            this.SuspendLayout();
            // 
            // grdcursos
            // 
            this.grdcursos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdcursos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdcursos.Location = new System.Drawing.Point(96, 75);
            this.grdcursos.Name = "grdcursos";
            this.grdcursos.RowHeadersWidth = 62;
            this.grdcursos.RowTemplate.Height = 28;
            this.grdcursos.Size = new System.Drawing.Size(622, 295);
            this.grdcursos.TabIndex = 0;
            // 
            // lblatras
            // 
            this.lblatras.AutoSize = true;
            this.lblatras.BackColor = System.Drawing.Color.Transparent;
            this.lblatras.Location = new System.Drawing.Point(642, 405);
            this.lblatras.Name = "lblatras";
            this.lblatras.Size = new System.Drawing.Size(117, 20);
            this.lblatras.TabIndex = 1;
            this.lblatras.Text = "                           ";
            this.lblatras.Click += new System.EventHandler(this.lblatras_Click);
            // 
            // Material1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblatras);
            this.Controls.Add(this.grdcursos);
            this.Name = "Material1";
            this.Text = "Material";
            this.Load += new System.EventHandler(this.Material_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Material1_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grdcursos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView grdcursos;
        private System.Windows.Forms.Label lblatras;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}