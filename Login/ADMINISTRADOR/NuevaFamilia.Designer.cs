namespace Login.ADMINISTRADOR
{
    partial class NuevaFamilia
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NuevaFamilia));
            this.btnconfirmar = new System.Windows.Forms.Button();
            this.txtname = new System.Windows.Forms.TextBox();
            this.lblnombre = new System.Windows.Forms.Label();
            this.checkedListBoxPatentes = new System.Windows.Forms.CheckedListBox();
            this.comboBoxRoles = new System.Windows.Forms.ComboBox();
            this.lblrol = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // btnconfirmar
            // 
            this.btnconfirmar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnconfirmar.Location = new System.Drawing.Point(572, 380);
            this.btnconfirmar.Name = "btnconfirmar";
            this.btnconfirmar.Size = new System.Drawing.Size(194, 58);
            this.btnconfirmar.TabIndex = 17;
            this.btnconfirmar.Text = "Confirmar";
            this.btnconfirmar.UseVisualStyleBackColor = false;
            this.btnconfirmar.Click += new System.EventHandler(this.btnconfirmar_Click_1);
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(592, 138);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(174, 26);
            this.txtname.TabIndex = 13;
            // 
            // lblnombre
            // 
            this.lblnombre.AutoSize = true;
            this.lblnombre.Location = new System.Drawing.Point(446, 142);
            this.lblnombre.Name = "lblnombre";
            this.lblnombre.Size = new System.Drawing.Size(65, 20);
            this.lblnombre.TabIndex = 9;
            this.lblnombre.Text = "Nombre";
            // 
            // checkedListBoxPatentes
            // 
            this.checkedListBoxPatentes.FormattingEnabled = true;
            this.checkedListBoxPatentes.Location = new System.Drawing.Point(450, 226);
            this.checkedListBoxPatentes.Name = "checkedListBoxPatentes";
            this.checkedListBoxPatentes.Size = new System.Drawing.Size(316, 119);
            this.checkedListBoxPatentes.TabIndex = 18;
            this.checkedListBoxPatentes.SelectedIndexChanged += new System.EventHandler(this.checkedListBoxPatentes_SelectedIndexChanged);
            // 
            // comboBoxRoles
            // 
            this.comboBoxRoles.FormattingEnabled = true;
            this.comboBoxRoles.Location = new System.Drawing.Point(592, 192);
            this.comboBoxRoles.Name = "comboBoxRoles";
            this.comboBoxRoles.Size = new System.Drawing.Size(174, 28);
            this.comboBoxRoles.TabIndex = 19;
            this.comboBoxRoles.SelectedIndexChanged += new System.EventHandler(this.comboBoxRoles_SelectedIndexChanged);
            // 
            // lblrol
            // 
            this.lblrol.AutoSize = true;
            this.lblrol.Location = new System.Drawing.Point(446, 192);
            this.lblrol.Name = "lblrol";
            this.lblrol.Size = new System.Drawing.Size(33, 20);
            this.lblrol.TabIndex = 20;
            this.lblrol.Text = "Rol";
            this.lblrol.Click += new System.EventHandler(this.label1_Click);
            // 
            // NuevaFamilia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblrol);
            this.Controls.Add(this.comboBoxRoles);
            this.Controls.Add(this.checkedListBoxPatentes);
            this.Controls.Add(this.btnconfirmar);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lblnombre);
            this.DoubleBuffered = true;
            this.Name = "NuevaFamilia";
            this.Text = "NuevaFamilia";
            this.Load += new System.EventHandler(this.NuevaFamilia_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NuevaFamilia_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnconfirmar;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label lblnombre;
        private System.Windows.Forms.CheckedListBox checkedListBoxPatentes;
        private System.Windows.Forms.ComboBox comboBoxRoles;
        private System.Windows.Forms.Label lblrol;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}