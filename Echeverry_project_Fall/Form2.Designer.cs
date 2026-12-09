namespace Echeverry_project_Fall
{
    partial class Form2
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
            lblXboxTaxRate = new Label();
            lblPlaystationTaxRate = new Label();
            lblPcTaxRate = new Label();
            label4 = new Label();
            txtXboxTaxRate = new TextBox();
            txtPlaystationTaxRate = new TextBox();
            txtPcTaxRate = new TextBox();
            btnReturn = new Button();
            SuspendLayout();
            // 
            // lblXboxTaxRate
            // 
            lblXboxTaxRate.AutoSize = true;
            lblXboxTaxRate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblXboxTaxRate.Location = new Point(48, 98);
            lblXboxTaxRate.Name = "lblXboxTaxRate";
            lblXboxTaxRate.Size = new Size(107, 21);
            lblXboxTaxRate.TabIndex = 0;
            lblXboxTaxRate.Text = "Xbox Tax Rate:";
            lblXboxTaxRate.Click += label1_Click;
            // 
            // lblPlaystationTaxRate
            // 
            lblPlaystationTaxRate.AutoSize = true;
            lblPlaystationTaxRate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlaystationTaxRate.Location = new Point(12, 153);
            lblPlaystationTaxRate.Name = "lblPlaystationTaxRate";
            lblPlaystationTaxRate.Size = new Size(149, 21);
            lblPlaystationTaxRate.TabIndex = 1;
            lblPlaystationTaxRate.Text = "Playstation Tax Rate:";
            // 
            // lblPcTaxRate
            // 
            lblPcTaxRate.AutoSize = true;
            lblPcTaxRate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPcTaxRate.Location = new Point(48, 203);
            lblPcTaxRate.Name = "lblPcTaxRate";
            lblPcTaxRate.Size = new Size(92, 21);
            lblPcTaxRate.TabIndex = 2;
            lblPcTaxRate.Text = "PC Tax Rate:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 192, 192);
            label4.Location = new Point(292, 32);
            label4.Name = "label4";
            label4.Size = new Size(163, 25);
            label4.TabIndex = 3;
            label4.Text = "Tax Rate Settings";
            // 
            // txtXboxTaxRate
            // 
            txtXboxTaxRate.Location = new Point(174, 100);
            txtXboxTaxRate.Name = "txtXboxTaxRate";
            txtXboxTaxRate.Size = new Size(100, 23);
            txtXboxTaxRate.TabIndex = 4;
            // 
            // txtPlaystationTaxRate
            // 
            txtPlaystationTaxRate.Location = new Point(174, 151);
            txtPlaystationTaxRate.Name = "txtPlaystationTaxRate";
            txtPlaystationTaxRate.Size = new Size(100, 23);
            txtPlaystationTaxRate.TabIndex = 5;
            // 
            // txtPcTaxRate
            // 
            txtPcTaxRate.Location = new Point(174, 201);
            txtPcTaxRate.Name = "txtPcTaxRate";
            txtPcTaxRate.Size = new Size(100, 23);
            txtPcTaxRate.TabIndex = 6;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(86, 277);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(75, 63);
            btnReturn.TabIndex = 7;
            btnReturn.Text = "&Return";
            btnReturn.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReturn);
            Controls.Add(txtPcTaxRate);
            Controls.Add(txtPlaystationTaxRate);
            Controls.Add(txtXboxTaxRate);
            Controls.Add(label4);
            Controls.Add(lblPcTaxRate);
            Controls.Add(lblPlaystationTaxRate);
            Controls.Add(lblXboxTaxRate);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblXboxTaxRate;
        private Label lblPlaystationTaxRate;
        private Label lblPcTaxRate;
        private Label label4;
        private TextBox txtXboxTaxRate;
        private TextBox txtPlaystationTaxRate;
        private TextBox txtPcTaxRate;
        private Button btnReturn;
    }
}