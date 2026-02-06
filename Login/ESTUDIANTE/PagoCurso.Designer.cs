namespace Login
{
    partial class PagoCurso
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PagoCurso));
            this.lblmontoapagar = new System.Windows.Forms.Label();
            this.btnConfirmarPago = new System.Windows.Forms.Button();
            this.cmbmetodo = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtmonto = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtcurso = new System.Windows.Forms.TextBox();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // lblmontoapagar
            // 
            this.lblmontoapagar.AutoSize = true;
            this.lblmontoapagar.Location = new System.Drawing.Point(456, 254);
            this.lblmontoapagar.Name = "lblmontoapagar";
            this.lblmontoapagar.Size = new System.Drawing.Size(119, 20);
            this.lblmontoapagar.TabIndex = 0;
            this.lblmontoapagar.Text = "Monto A Pagar:";
            // 
            // btnConfirmarPago
            // 
            this.btnConfirmarPago.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnConfirmarPago.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnConfirmarPago.Location = new System.Drawing.Point(584, 311);
            this.btnConfirmarPago.Name = "btnConfirmarPago";
            this.btnConfirmarPago.Size = new System.Drawing.Size(142, 46);
            this.btnConfirmarPago.TabIndex = 2;
            this.btnConfirmarPago.Text = "Confirmar Pago";
            this.btnConfirmarPago.UseVisualStyleBackColor = false;
            this.btnConfirmarPago.Click += new System.EventHandler(this.btnConfirmarPago_Click);
            // 
            // cmbmetodo
            // 
            this.cmbmetodo.FormattingEnabled = true;
            this.cmbmetodo.Items.AddRange(new object[] {
            "Efectivo",
            "Tarjeta",
            "Mercado Pago"});
            this.cmbmetodo.Location = new System.Drawing.Point(602, 198);
            this.cmbmetodo.Name = "cmbmetodo";
            this.cmbmetodo.Size = new System.Drawing.Size(124, 28);
            this.cmbmetodo.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(456, 206);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Método de pago";
            // 
            // txtmonto
            // 
            this.txtmonto.Location = new System.Drawing.Point(602, 248);
            this.txtmonto.Name = "txtmonto";
            this.txtmonto.Size = new System.Drawing.Size(124, 26);
            this.txtmonto.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(456, 155);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Curso";
            // 
            // txtcurso
            // 
            this.txtcurso.Location = new System.Drawing.Point(602, 151);
            this.txtcurso.Name = "txtcurso";
            this.txtcurso.Size = new System.Drawing.Size(124, 26);
            this.txtcurso.TabIndex = 7;
            // 
            // PagoCurso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.txtcurso);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtmonto);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbmetodo);
            this.Controls.Add(this.btnConfirmarPago);
            this.Controls.Add(this.lblmontoapagar);
            this.DoubleBuffered = true;
            this.Name = "PagoCurso";
            this.Text = "PagoCurso";
            this.Load += new System.EventHandler(this.PagoCurso_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PagoCurso_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblmontoapagar;
        private System.Windows.Forms.Button btnConfirmarPago;
        private System.Windows.Forms.ComboBox cmbmetodo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtmonto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtcurso;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}