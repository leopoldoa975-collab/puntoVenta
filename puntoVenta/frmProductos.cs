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
    public partial class frmProductos : Form
    {
        public frmProductos()
        {
            InitializeComponent();
        }

        private void MostrarProductos()
        {
            try
            {
                Conexion conexion = new Conexion();

                MySqlConnection con = conexion.GetConnector();

                string consulta = "SELECT * FROM productos";

                MySqlDataAdapter da = new MySqlDataAdapter(consulta, con);

                DataTable tabla = new DataTable();

                da.Fill(tabla);

                dgvProductos.DataSource = tabla;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            decimal precio;
            int stock;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Precio inválido.");
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Stock inválido.");
                return;
            }

            try
            {
                Conexion conexion = new Conexion();

                MySqlConnection con = conexion.GetConnector();

                string consulta = @"INSERT INTO productos
                (codigo,Nombre, Busqueda,precio,stock)
                VALUES
                (@codigo,@Nombre,@Busqueda,@precio,@stock)";

                MySqlCommand cmd = new MySqlCommand(consulta, con);

                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.Parameters.AddWithValue("@Busqueda", txtBusqueda.Text);
                cmd.Parameters.AddWithValue("@precio", precio);
                cmd.Parameters.AddWithValue("@stock", stock);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Producto guardado.");

                MostrarProductos();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void dgvProductos_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNombre.Text = dgvProductos.CurrentRow.Cells[0].Value.ToString();
                txtCodigo.Text = dgvProductos.CurrentRow.Cells[1].Value.ToString();
                txtBusqueda.Text = dgvProductos.CurrentRow.Cells[2].Value.ToString();
                txtPrecio.Text = dgvProductos.CurrentRow.Cells[3].Value.ToString();
                txtStock.Text = dgvProductos.CurrentRow.Cells[4].Value.ToString();
            }
        }
        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            try
            {
                Conexion conexion = new Conexion();

                MySqlConnection con = conexion.GetConnector();

                string consulta = @"UPDATE productos
                SET
                codigo=@codigo,
                descripcion=@descripcion,
                precio=@precio,
                stock=@stock
                WHERE producto_id=@id";

                MySqlCommand cmd = new MySqlCommand(consulta, con);

                cmd.Parameters.AddWithValue("@id", txtNombre.Text);
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.Parameters.AddWithValue("@descripcion", txtBusqueda.Text);
                cmd.Parameters.AddWithValue("@precio", txtPrecio.Text);
                cmd.Parameters.AddWithValue("@stock", txtStock.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Producto actualizado.");

                MostrarProductos();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea eliminar este producto?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    Conexion conexion = new Conexion();

                    MySqlConnection con = conexion.GetConnector();

                    string consulta = "DELETE FROM productos WHERE producto_id=@id";

                    MySqlCommand cmd = new MySqlCommand(consulta, con);

                    cmd.Parameters.AddWithValue("@id", txtNombre.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Producto eliminado.");

                    MostrarProductos();

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void txtBusqueda_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                Conexion conexion = new Conexion();

                using (MySqlConnection con = conexion.GetConnector())
                {
                    if (con == null)
                        return;

                    string sql = @"SELECT *FROM productos WHERE codigo LIKE @buscar OR descripcion LIKE @buscar";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                    da.SelectCommand.Parameters.AddWithValue("@buscar", "%" + txtBusqueda.Text.Trim() + "%");

                    DataTable tabla = new DataTable();

                    da.Fill(tabla);

                    dgvProductos.DataSource = tabla;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
