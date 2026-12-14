namespace Echeverry_project_Fall
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            txtGameName = new TextBox();
            label3 = new Label();
            txtGamePrice = new TextBox();
            lstOut = new ListBox();
            btnCalculate = new Button();
            btnDelete = new Button();
            btnExit = new Button();
            groupBox1 = new GroupBox();
            radPC = new RadioButton();
            radPlayStation = new RadioButton();
            radXbox = new RadioButton();
            openFileDialog1 = new OpenFileDialog();
            menuStrip1 = new MenuStrip();
            transactionsToolStripMenuItem = new ToolStripMenuItem();
            displayTransactionsByPlatformToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem1 = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 192, 192);
            label1.Location = new Point(237, 32);
            label1.Name = "label1";
            label1.Size = new Size(280, 25);
            label1.TabIndex = 0;
            label1.Text = "Video Game Transaction Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(95, 113);
            label2.Name = "label2";
            label2.Size = new Size(101, 21);
            label2.TabIndex = 1;
            label2.Text = "Game Name ";
            // 
            // txtGameName
            // 
            txtGameName.Location = new Point(237, 111);
            txtGameName.Name = "txtGameName";
            txtGameName.Size = new Size(144, 23);
            txtGameName.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(95, 179);
            label3.Name = "label3";
            label3.Size = new Size(93, 21);
            label3.TabIndex = 3;
            label3.Text = "Game Price ";
            // 
            // txtGamePrice
            // 
            txtGamePrice.Location = new Point(237, 179);
            txtGamePrice.Name = "txtGamePrice";
            txtGamePrice.Size = new Size(144, 23);
            txtGamePrice.TabIndex = 4;
            // 
            // lstOut
            // 
            lstOut.FormattingEnabled = true;
            lstOut.Location = new Point(57, 238);
            lstOut.Name = "lstOut";
            lstOut.Size = new Size(455, 124);
            lstOut.TabIndex = 5;
            lstOut.TabStop = false;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(57, 398);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(75, 57);
            btnCalculate.TabIndex = 6;
            btnCalculate.Text = "&Calculate && Display";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(251, 398);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 57);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Cl&ear";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(437, 398);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 55);
            btnExit.TabIndex = 8;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radPC);
            groupBox1.Controls.Add(radPlayStation);
            groupBox1.Controls.Add(radXbox);
            groupBox1.Location = new Point(650, 190);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(114, 172);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Select Platform";
            // 
            // radPC
            // 
            radPC.AutoSize = true;
            radPC.Location = new Point(14, 108);
            radPC.Name = "radPC";
            radPC.Size = new Size(40, 19);
            radPC.TabIndex = 2;
            radPC.TabStop = true;
            radPC.Text = "PC";
            radPC.UseVisualStyleBackColor = true;
            radPC.CheckedChanged += radPC_CheckedChanged;
            // 
            // radPlayStation
            // 
            radPlayStation.AutoSize = true;
            radPlayStation.Location = new Point(14, 73);
            radPlayStation.Name = "radPlayStation";
            radPlayStation.Size = new Size(84, 19);
            radPlayStation.TabIndex = 1;
            radPlayStation.TabStop = true;
            radPlayStation.Text = "PlayStation";
            radPlayStation.UseVisualStyleBackColor = true;
            radPlayStation.CheckedChanged += radPlayStation_CheckedChanged;
            // 
            // radXbox
            // 
            radXbox.AutoSize = true;
            radXbox.Location = new Point(14, 32);
            radXbox.Name = "radXbox";
            radXbox.Size = new Size(52, 19);
            radXbox.TabIndex = 0;
            radXbox.TabStop = true;
            radXbox.Text = "Xbox";
            radXbox.UseVisualStyleBackColor = true;
            radXbox.CheckedChanged += radXbox_CheckedChanged;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "config.txt";
            openFileDialog1.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            openFileDialog1.Title = "Select Configuration File";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { transactionsToolStripMenuItem, settingsToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 10;
            menuStrip1.Text = "menuStrip1";
            // 
            // transactionsToolStripMenuItem
            // 
            transactionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { displayTransactionsByPlatformToolStripMenuItem });
            transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            transactionsToolStripMenuItem.Size = new Size(117, 20);
            transactionsToolStripMenuItem.Text = "Special Operations";
            transactionsToolStripMenuItem.Click += transactionsToolStripMenuItem_Click;
            // 
            // displayTransactionsByPlatformToolStripMenuItem
            // 
            displayTransactionsByPlatformToolStripMenuItem.Name = "displayTransactionsByPlatformToolStripMenuItem";
            displayTransactionsByPlatformToolStripMenuItem.Size = new Size(245, 22);
            displayTransactionsByPlatformToolStripMenuItem.Text = "Display Transactions by Platform";
            displayTransactionsByPlatformToolStripMenuItem.Click += displayTransactionsByPlatformToolStripMenuItem_Click;
            // 
            // settingsToolStripMenuItem1
            // 
            settingsToolStripMenuItem1.Name = "settingsToolStripMenuItem1";
            settingsToolStripMenuItem1.Size = new Size(61, 20);
            settingsToolStripMenuItem1.Text = "Settings";
            settingsToolStripMenuItem1.Click += settingsToolStripMenuItem1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 505);
            Controls.Add(groupBox1);
            Controls.Add(btnExit);
            Controls.Add(btnDelete);
            Controls.Add(btnCalculate);
            Controls.Add(lstOut);
            Controls.Add(txtGamePrice);
            Controls.Add(label3);
            Controls.Add(txtGameName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Echeverry_Project_Fall";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtGameName;
        private Label label3;
        private TextBox txtGamePrice;
        private ListBox lstOut;
        private Button btnCalculate;
        private Button btnDelete;
        private Button btnExit;
        private GroupBox groupBox1;
        private RadioButton radPC;
        private RadioButton radPlayStation;
        private RadioButton radXbox;
        private OpenFileDialog openFileDialog1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem transactionsToolStripMenuItem;
        private ToolStripMenuItem displayTransactionsByPlatformToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem1;
    }
}
