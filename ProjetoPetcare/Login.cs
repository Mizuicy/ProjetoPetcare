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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario;
            int senha;

            usuario = TxtUsuario.Text;
            senha = Convert.ToInt32(TxtSenha.Text);

            if (usuario == "admin" && senha == 123)
            {
                frmMenuPrincipal menu = new frmMenuPrincipal();
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos!");

            }
        }
    }
}
