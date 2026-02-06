namespace Login
{
    partial class contenido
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(contenido));
            this.grdcontenido = new System.Windows.Forms.DataGridView();
            this.lblvolver = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.grdcontenido)).BeginInit();
            this.SuspendLayout();
            // 
            // grdcontenido
            // 
            this.grdcontenido.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdcontenido.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdcontenido.Location = new System.Drawing.Point(81, 85);
            this.grdcontenido.Name = "grdcontenido";
            this.grdcontenido.RowHeadersWidth = 62;
            this.grdcontenido.RowTemplate.Height = 28;
            this.grdcontenido.Size = new System.Drawing.Size(645, 292);
            this.grdcontenido.TabIndex = 0;
            // 
            // lblvolver
            // 
            this.lblvolver.BackColor = System.Drawing.Color.Transparent;
            this.lblvolver.Location = new System.Drawing.Point(636, 398);
            this.lblvolver.Name = "lblvolver";
            this.lblvolver.Size = new System.Drawing.Size(152, 43);
            this.lblvolver.TabIndex = 1;
            this.lblvolver.Click += new System.EventHandler(this.lblvolver_Click);
            // 
            // contenido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblvolver);
            this.Controls.Add(this.grdcontenido);
            this.Name = "contenido";
            this.Text = "contenido";
            this.Load += new System.EventHandler(this.contenido_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.contenido_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grdcontenido)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView grdcontenido;
        private System.Windows.Forms.Label lblvolver;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}