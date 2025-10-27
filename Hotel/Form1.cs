using System;
using System.Diagnostics;

namespace Hotel
{
    public partial class Form1 : Form
    {
        int progress = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progress += 1;
            progressBar1.Value = progress;

            if (progress >= 100)
            {
                timer1.Stop();

                // Abre o form principal e fecha o splash
                MainForm main = new MainForm();
                main.Show();

                this.Hide(); // ou this.Close();
            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {
           
        }
    }
}
