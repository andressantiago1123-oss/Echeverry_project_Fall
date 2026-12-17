using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Echeverry_project_Fall
{
    public partial class Form2 : Form
    {
        internal string configFileName = "config.txt";
        public Form2()
        {
            InitializeComponent();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            double tempXbox;
            double tempPlaystation;
            double tempPc;

            bool xboxValid;
            bool playstationValid;
            bool pcValid;

            StreamWriter outputFile;

            lblError.Text = "";

            xboxValid = double.TryParse(txtXboxTaxRate.Text, out tempXbox);
            playstationValid = double.TryParse(txtPlaystationTaxRate.Text, out tempPlaystation);
            pcValid = double.TryParse(txtPcTaxRate.Text, out tempPc);

            if (xboxValid && playstationValid && pcValid)
            {
                VideoGame.XboxTaxRate = tempXbox;
                VideoGame.PlaystationTaxRate = tempPlaystation;
                VideoGame.PcTaxRate = tempPc;

                outputFile = File.CreateText(configFileName);
                outputFile.WriteLine(VideoGame.XboxTaxRate);
                outputFile.WriteLine(VideoGame.PlaystationTaxRate);
                outputFile.WriteLine(VideoGame.PcTaxRate);
                outputFile.Close();

                this.Hide();
            }
           else
            {
                if (!xboxValid)
                {
                    lblError.Text += "Xbox Tax Rate must be a valid number.\n";
                }
                if (!playstationValid)
                {
                    lblError.Text += "Playstation Tax Rate must be a valid number.\n";
                }
                if (!pcValid)
                {
                    lblError.Text += "PC Tax Rate must be a valid number.\n";
                }

            }

           
        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            txtXboxTaxRate.Text = VideoGame.XboxTaxRate.ToString();
            txtPlaystationTaxRate.Text = VideoGame.PlaystationTaxRate.ToString();
            txtPcTaxRate.Text = VideoGame.PcTaxRate.ToString();


        }
    }
}
