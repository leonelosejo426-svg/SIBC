namespace SIBC.SubFormularios
{
    partial class SubImprimir_Colillas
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
            this.btnTikes = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtLotes = new System.Windows.Forms.TextBox();
            this.rbSobrante = new System.Windows.Forms.RadioButton();
            this.Pd_PrintPage = new System.Drawing.Printing.PrintDocument();
            this.SuspendLayout();
            // 
            // btnTikes
            // 
            this.btnTikes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTikes.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTikes.Location = new System.Drawing.Point(317, 179);
            this.btnTikes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTikes.Name = "btnTikes";
            this.btnTikes.Size = new System.Drawing.Size(135, 32);
            this.btnTikes.TabIndex = 5;
            this.btnTikes.Text = "Ver Tikets";
            this.btnTikes.UseVisualStyleBackColor = true;
            this.btnTikes.Click += new System.EventHandler(this.btnTikes_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.Location = new System.Drawing.Point(28, 179);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(93, 32);
            this.btnSalir.TabIndex = 4;
            this.btnSalir.Text = "⍈ Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 19);
            this.label1.TabIndex = 6;
            this.label1.Text = "Lotes:";
            // 
            // txtLotes
            // 
            this.txtLotes.Location = new System.Drawing.Point(28, 44);
            this.txtLotes.Multiline = true;
            this.txtLotes.Name = "txtLotes";
            this.txtLotes.Size = new System.Drawing.Size(390, 117);
            this.txtLotes.TabIndex = 7;
            // 
            // rbSobrante
            // 
            this.rbSobrante.AutoSize = true;
            this.rbSobrante.Location = new System.Drawing.Point(192, 188);
            this.rbSobrante.Name = "rbSobrante";
            this.rbSobrante.Size = new System.Drawing.Size(82, 23);
            this.rbSobrante.TabIndex = 8;
            this.rbSobrante.TabStop = true;
            this.rbSobrante.Text = "Sobrante";
            this.rbSobrante.UseVisualStyleBackColor = true;
            // 
            // Pd_PrintPage
            // 
            this.Pd_PrintPage.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.Pd_PrintPage_PrintPage);
            // 
            // SubImprimir_Colillas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 239);
            this.Controls.Add(this.rbSobrante);
            this.Controls.Add(this.txtLotes);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnTikes);
            this.Controls.Add(this.btnSalir);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "SubImprimir_Colillas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SubImprimir_Colillas";
            this.Load += new System.EventHandler(this.SubImprimir_Colillas_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnTikes;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtLotes;
        private System.Windows.Forms.RadioButton rbSobrante;
        private System.Drawing.Printing.PrintDocument Pd_PrintPage;
    }
}