namespace Login.ADMINISTRADOR
{
    partial class QUITARFAMILIAUsuario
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
            this.lblvolver = new System.Windows.Forms.Label();
            this.btnconfirmar = new System.Windows.Forms.Button();
            this.grdusers = new System.Windows.Forms.DataGridView();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.grdusers)).BeginInit();
            this.SuspendLayout();
            // 
            // lblvolver
            // 
            this.lblvolver.BackColor = System.Drawing.Color.Transparent;
            this.lblvolver.Location = new System.Drawing.Point(15, 402);
            this.lblvolver.Name = "lblvolver";
            this.lblvolver.Size = new System.Drawing.Size(142, 42);
            this.lblvolver.TabIndex = 22;
            this.lblvolver.Click += new System.EventHandler(this.lblvolver_Click);
            // 
            // btnconfirmar
            // 
            this.btnconfirmar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnconfirmar.Location = new System.Drawing.Point(622, 402);
            this.btnconfirmar.Name = "btnconfirmar";
            this.btnconfirmar.Size = new System.Drawing.Size(168, 38);
            this.btnconfirmar.TabIndex = 21;
            this.btnconfirmar.Text = "Confirmar";
            this.btnconfirmar.UseVisualStyleBackColor = false;
            this.btnconfirmar.Click += new System.EventHandler(this.btnconfirmar_Click);
            // 
            // grdusers
            // 
            this.grdusers.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.grdusers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdusers.Location = new System.Drawing.Point(110, 55);
            this.grdusers.Name = "grdusers";
            this.grdusers.RowHeadersWidth = 62;
            this.grdusers.RowTemplate.Height = 28;
            this.grdusers.Size = new System.Drawing.Size(562, 338);
            this.grdusers.TabIndex = 20;
            // 
            // QUITARFAMILIAUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblvolver);
            this.Controls.Add(this.btnconfirmar);
            this.Controls.Add(this.grdusers);
            this.Name = "QUITARFAMILIAUsuario";
            this.Text = "QUITARFAMILIAUsuario";
            this.Load += new System.EventHandler(this.QUITARFAMILIAUsuario_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QUITARFAMILIAUsuario_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grdusers)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblvolver;
        private System.Windows.Forms.Button btnconfirmar;
        private System.Windows.Forms.DataGridView grdusers;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}