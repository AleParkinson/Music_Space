namespace Login.COORDINADOR
{
    partial class ListadosProfes1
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
            this.listProfeNoAsinados = new System.Windows.Forms.ListView();
            this.listProfeAsignado = new System.Windows.Forms.ListView();
            this.btnasignar = new System.Windows.Forms.Button();
            this.btndesasignar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblvolver = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // listProfeNoAsinados
            // 
            this.listProfeNoAsinados.HideSelection = false;
            this.listProfeNoAsinados.Location = new System.Drawing.Point(486, 137);
            this.listProfeNoAsinados.Name = "listProfeNoAsinados";
            this.listProfeNoAsinados.Size = new System.Drawing.Size(289, 261);
            this.listProfeNoAsinados.TabIndex = 0;
            this.listProfeNoAsinados.UseCompatibleStateImageBehavior = false;
            // 
            // listProfeAsignado
            // 
            this.listProfeAsignado.HideSelection = false;
            this.listProfeAsignado.Location = new System.Drawing.Point(26, 137);
            this.listProfeAsignado.Name = "listProfeAsignado";
            this.listProfeAsignado.Size = new System.Drawing.Size(292, 261);
            this.listProfeAsignado.TabIndex = 1;
            this.listProfeAsignado.UseCompatibleStateImageBehavior = false;
            this.listProfeAsignado.SelectedIndexChanged += new System.EventHandler(this.listProfeAsignado_SelectedIndexChanged);
            // 
            // btnasignar
            // 
            this.btnasignar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnasignar.Location = new System.Drawing.Point(486, 405);
            this.btnasignar.Name = "btnasignar";
            this.btnasignar.Size = new System.Drawing.Size(166, 34);
            this.btnasignar.TabIndex = 2;
            this.btnasignar.Text = "Asignar Profesor";
            this.btnasignar.UseVisualStyleBackColor = false;
            this.btnasignar.Click += new System.EventHandler(this.btnasignar_Click);
            // 
            // btndesasignar
            // 
            this.btndesasignar.AutoSize = true;
            this.btndesasignar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btndesasignar.Location = new System.Drawing.Point(26, 405);
            this.btndesasignar.Name = "btndesasignar";
            this.btndesasignar.Size = new System.Drawing.Size(177, 35);
            this.btndesasignar.TabIndex = 3;
            this.btndesasignar.Text = "Desagsignar Profesor";
            this.btndesasignar.UseVisualStyleBackColor = false;
            this.btndesasignar.Click += new System.EventHandler(this.btndesasignar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(680, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Volver Atrás";
            // 
            // lblvolver
            // 
            this.lblvolver.BackColor = System.Drawing.Color.Transparent;
            this.lblvolver.Location = new System.Drawing.Point(684, 9);
            this.lblvolver.Name = "lblvolver";
            this.lblvolver.Size = new System.Drawing.Size(104, 17);
            this.lblvolver.TabIndex = 5;
            this.lblvolver.Text = "Volver Atrás";
            this.lblvolver.Click += new System.EventHandler(this.lblvolver_Click);
            // 
            // ListadosProfes1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 449);
            this.Controls.Add(this.lblvolver);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btndesasignar);
            this.Controls.Add(this.btnasignar);
            this.Controls.Add(this.listProfeAsignado);
            this.Controls.Add(this.listProfeNoAsinados);
            this.Name = "ListadosProfes1";
            this.Text = "ListadosProfes1";
            this.Load += new System.EventHandler(this.ListadosProfes1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListadosProfes1_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listProfeNoAsinados;
        private System.Windows.Forms.ListView listProfeAsignado;
        private System.Windows.Forms.Button btnasignar;
        private System.Windows.Forms.Button btndesasignar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblvolver;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}