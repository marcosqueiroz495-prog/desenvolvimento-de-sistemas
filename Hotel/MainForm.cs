using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Cria uma nova instância do outro form
            Booking main = new Booking();

            // Abre o novo form
            main.Show();

            // Fecha (ou esconde) o form atual
            this.Hide();  // ou this.Close();
        }

        private void btn_premium_Click(object sender, EventArgs e)
        {
            // Cria uma nova instância do outro form
            Booking main = new Booking();

            // Abre o novo form
            main.Show();

            // Fecha (ou esconde) o form atual
            this.Hide();  // ou this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Cria uma nova instância do outro form
            Historico main = new Historico();

            // Abre o novo form
            main.Show();

            // Fecha (ou esconde) o form atual
            this.Hide();  // ou this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Cria uma nova instância do outro form
            Mensagens main = new Mensagens();

            // Abre o novo form
            main.Show();

            // Fecha (ou esconde) o form atual
            this.Hide();  // ou this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Cria uma nova instância do outro form
            Perfil main = new Perfil();

            // Abre o novo form
            main.Show();

            // Fecha (ou esconde) o form atual
            this.Hide();  // ou this.Close();
        }
    }
}
