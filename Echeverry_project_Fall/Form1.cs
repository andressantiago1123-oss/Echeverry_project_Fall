using System.Runtime.InteropServices.ObjectiveC;

namespace Echeverry_project_Fall
{
    public partial class Form1 : Form
    {
        private const string OUTPUT_LISTBOX = "Listbox";
        private const string OUTPUT_FILE = "File";
        private const string OUTPUT_BOTH = "Both";
        private VideoGame myGame;
        private string selectedPlatform = "Xbox";

        private string fileName = "transactions.txt";
        private string configFileName = "config.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            radXbox.Checked = true;
            ReadConfigFile();
        }

        private void ReadConfigFile()
        {
            StreamReader inputFile = null;
            bool fileSuccess = false;

            do
            {
                try
                {
                    inputFile = new StreamReader(configFileName);

                    VideoGame.XboxTaxRate = double.Parse(inputFile.ReadLine());
                    VideoGame.PlaystationTaxRate = double.Parse(inputFile.ReadLine());
                    VideoGame.PcTaxRate = double.Parse(inputFile.ReadLine());

                    fileSuccess = true;
                }
                catch (Exception ex)
                {
                    lstOut.Items.Add("Error reading configuration file: " + ex.Message);

                    if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        configFileName = openFileDialog1.FileName;
                    }
                    else
                    {
                        fileSuccess = true;
                    }
                }
                finally
                {
                    if (inputFile != null)
                    {
                        inputFile.Close();
                    }
                }
            } while (fileSuccess == false);
        }





        private void btnDelete_Click(object sender, EventArgs e)
        {
            txtGameName.Clear();
            txtGamePrice.Clear();
            lstOut.Items.Clear();

            radXbox.Checked = true;
            txtGameName.Focus();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {


            double price = 0.0;
            bool isPriceValid = double.TryParse(txtGamePrice.Text, out price);

            if (isPriceValid && price >= 0)
            {
                string name = txtGameName.Text;

                myGame = new VideoGame(name, price, selectedPlatform);

                DisplayOutput(myGame.ToString(), OUTPUT_BOTH);

            }
            else
            {
               DisplayOutput("ERROR: Please enter a valid numeric price.", OUTPUT_LISTBOX);
            }
        }
        private void DisplayOutput(String message, string outputType)
        {
            string[] lines = message.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

            if (outputType == OUTPUT_LISTBOX || outputType == OUTPUT_BOTH)
            {
                foreach (string line in lines)
                {
                    lstOut.Items.Add(line);
                }
                lstOut.Items.Add("-----------------------------------------");
            }

            if (outputType == OUTPUT_FILE || outputType == OUTPUT_BOTH)
            {
                StreamWriter outputFile = new StreamWriter(fileName, true);
                outputFile.WriteLine("------ NEW TRANSACTION (" + DateTime.Now.ToString() + ") ------");
                foreach (string line in lines)
                {
                    outputFile.WriteLine(line);
                }
                outputFile.WriteLine();
                outputFile.Close();
            }
        }










        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void radXbox_CheckedChanged(object sender, EventArgs e)
        {
            if (radXbox.Checked)
            {
                selectedPlatform = VideoGame.XBOX_CHOICE;
            }
        }

        private void radPlayStation_CheckedChanged(object sender, EventArgs e)
        {
            if (radPlayStation.Checked)
            {
                selectedPlatform = VideoGame.PLAYSTATION_CHOICE;
            }
        }

        private void radPC_CheckedChanged(object sender, EventArgs e)
        {
            if (radPC.Checked)
            {
                selectedPlatform = VideoGame.PC_CHOICE;
            }
        }

        private void displayTransactionsByPlatformToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string[] logLines = new string[1000];
            int count = 0;
            StreamReader inputFile = null;

            try
            {
                inputFile = new StreamReader(fileName);
                while (!inputFile.EndOfStream && count < logLines.Length)
                {
                    logLines[count] = inputFile.ReadLine();
                    count++;
                }
            }
            catch (Exception ex)
            {
                lstOut.Items.Add("Error reading log file: " + ex.Message);
                return;
            }
            finally
            {
                if (inputFile != null)
                {
                    inputFile.Close();
                }
            }

            lstOut.Items.Clear();
            lstOut.Items.Add("=== Transactions for " + selectedPlatform + " ===");

            for (int i = 0; i < count; i++)
            {
                if (logLines[i] == "Platform: " + selectedPlatform)
                {
                    for (int j = i - 2; j <= i + 4; j++)
                    {
                        if (j >= 0 && j < count)
                        {
                            lstOut.Items.Add(logLines[j]);
                        }
                    }
                    lstOut.Items.Add("-----------------------------------------");
                }
            }    
        }
    }
}
