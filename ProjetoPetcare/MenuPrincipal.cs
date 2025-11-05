using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoPetcare
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LblSenha_Click(object sender, EventArgs e)
        {

        }

        private void btnCadastroCliente_Click(object sender, EventArgs e)
        {
            frmCliente abrir = new frmCliente();
            abrir.Show();
            this.Hide();
        }

        private void btnCadastroAnimal_Click(object sender, EventArgs e)
        {
            frmAnimal abrir = new frmAnimal();
            abrir.Show();
            this.Hide();
        }

        private void btnCadastroVeterianario_Click(object sender, EventArgs e)
        {
            frmVeterinario abrir = new frmVeterinario();
            abrir.Show();
            this.Hide();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
