using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace puntoVenta.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }
        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            frmPrincipal principal = new frmPrincipal();
            this.Hide();
            principal.Show();

            if (txtUser.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            try
            {
                Conexion c = new Conexion();

                MySqlConnection con = c.GetConnector();

                string sql = "SELECT nombre_completo FROM usuarios WHERE username=@u AND password=@p";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                object nombre = cmd.ExecuteScalar();

                if (nombre != null)
                {
                    MessageBox.Show("Bienvenido " + nombre);

                    frmPrincipal f = new frmPrincipal();
                    f.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
