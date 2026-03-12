namespace WinFormsImc
{
    partial class FormImc
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormImc));
            pblogo = new PictureBox();
            lbPeso = new Label();
            lbAltura = new Label();
            txtPeso = new TextBox();
            txtAltura = new TextBox();
            btnImc = new Button();
            ((System.ComponentModel.ISupportInitialize)pblogo).BeginInit();
            SuspendLayout();
            // 
            // pblogo
            // 
            pblogo.Image = (Image)resources.GetObject("pblogo.Image");
            pblogo.Location = new Point(13, 11);
            pblogo.Name = "pblogo";
            pblogo.Size = new Size(113, 98);
            pblogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pblogo.TabIndex = 0;
            pblogo.TabStop = false;
            // 
            // lbPeso
            // 
            lbPeso.AutoSize = true;
            lbPeso.Location = new Point(138, 15);
            lbPeso.Name = "lbPeso";
            lbPeso.Size = new Size(32, 15);
            lbPeso.TabIndex = 1;
            lbPeso.Text = "Peso";
            // 
            // lbAltura
            // 
            lbAltura.AutoSize = true;
            lbAltura.Location = new Point(138, 45);
            lbAltura.Name = "lbAltura";
            lbAltura.Size = new Size(39, 15);
            lbAltura.TabIndex = 2;
            lbAltura.Text = "Altura";
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(183, 12);
            txtPeso.Name = "txtPeso";
            txtPeso.PlaceholderText = "Informe seu peso";
            txtPeso.Size = new Size(115, 23);
            txtPeso.TabIndex = 3;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(183, 42);
            txtAltura.Name = "txtAltura";
            txtAltura.PlaceholderText = "Informe sua altura";
            txtAltura.Size = new Size(115, 23);
            txtAltura.TabIndex = 4;
            // 
            // btnImc
            // 
            btnImc.Location = new Point(140, 80);
            btnImc.Name = "btnImc";
            btnImc.Size = new Size(158, 23);
            btnImc.TabIndex = 5;
            btnImc.Text = "Gerar";
            btnImc.UseVisualStyleBackColor = true;
            btnImc.Click += btnImc_Click;
            // 
            // FormImc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(314, 126);
            Controls.Add(btnImc);
            Controls.Add(txtAltura);
            Controls.Add(txtPeso);
            Controls.Add(lbAltura);
            Controls.Add(lbPeso);
            Controls.Add(pblogo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormImc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IMC";
            ((System.ComponentModel.ISupportInitialize)pblogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pblogo;
        private Label lbPeso;
        private Label lbAltura;
        private TextBox txtPeso;
        private TextBox txtAltura;
        private Button btnImc;
    }
}
