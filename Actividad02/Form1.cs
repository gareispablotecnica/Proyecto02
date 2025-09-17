using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//---> Librerias para Utilizar SQLSERVER
using System.Data.Sql;
using System.Data.SqlClient;

namespace Actividad02
{
    public partial class Form1 : Form
    {
        //--> Ruta Absoluta Global para la Base de Datos
        private string RutaBD = "Data Source=DESKTOP-A676SNO\\SQLEXPRESS04;Initial Catalog=Proyecto01;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Cerrar_Click(object sender, EventArgs e)
        {
            // ---> Botón de Cerrar la Aplicación.
            Application.Exit();
        }

        private void minimizar_Click(object sender, EventArgs e)
        {
            // ---> Botón para Minimizar la Aplicación
            WindowState = FormWindowState.Minimized;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            using (SqlConnection ConexionBD = new SqlConnection(RutaBD))
            {
                //---> Camino Valido
                try
                {
                    ConexionBD.Open();
                    string Query = "INSERT INTO Productos(Codigo,Nombre,Precio,Cantidad,Descripcion)VALUES(@Codigo,@Nombre,@Precio,@Cantidad,@Descripcion)";
                    using (SqlCommand Comando = new SqlCommand(Query, ConexionBD))
                    {
                        //---> Pasamos los Parámetros a validar
                        Comando.Parameters.AddWithValue("@Codigo", txtCodigo.Text);
                        Comando.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                        Comando.Parameters.AddWithValue("@Precio", txtPrecio.Text);
                        Comando.Parameters.AddWithValue("@Cantidad", txtCantidad.Text);
                        Comando.Parameters.AddWithValue("@Descripcion", rcDescripción.Text);
                        //---> Renderizamos la Consulta
                        Comando.ExecuteNonQuery();
                        //---> Mensaje en Pantalla de Confirmación
                        MessageBox.Show("Datos Registrados");
                        //---> Invocar el Método de Limpieza
                        LimpiarParámetros();
                        ActualizarTabla();
                    }
                    ConexionBD.Close();
                }
                //---> Indica el Error de la Consulta
                catch (Exception Error)
                {
                    //---> Mensaje en Pantalla del Error
                    //---> ToString() : Convierte el Valor a Texto
                    MessageBox.Show("El error esta en: " + Error.ToString());
                }
            }
        }

        //---> Método de Limpieza
        private void LimpiarParámetros()
        {
            txtCodigo.Text = "";
            txtCantidad.Text = "";
            txtNombre.Text = "";
            txtPrecio.Text = "";
            rcDescripción.Text = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'proyecto01DataSet.Productos' Puede moverla o quitarla según sea necesario.
            this.productosTableAdapter.Fill(this.proyecto01DataSet.Productos);

        }


        private void ActualizarTabla()
        {
            using (SqlConnection ConexionBD = new SqlConnection(RutaBD))
            {
                try
                {
                    ConexionBD.Open();
                    string Query = "SELECT * FROM Productos";
                    //---> Traer los Datos de la Base de Datos al DataGrid
                    using (SqlDataAdapter da = new SqlDataAdapter(Query, ConexionBD))
                    {
                        //-->Invocar la Tabla
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        //--> Enviar los Datos al DataGridView
                        TablaProductos.DataSource = dt;
                    }
                    ConexionBD.Close();
                }
                catch (Exception Error)
                {
                    MessageBox.Show("El Error está en: " + Error.ToString());
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection ConexionBD = new SqlConnection(RutaBD))
            {
                //---> Camino Valido
                try
                {
                    ConexionBD.Open();
                    string Query = "UPDATE SET Productos(Codigo,Nombre,Precio,Cantidad,Descripcion)VALUES(@Codigo,@Nombre,@Precio,@Cantidad,@Descripcion)";
                    using (SqlCommand Comando = new SqlCommand(Query, ConexionBD))
                    {
                        //---> Pasamos los Parámetros a validar
                        Comando.Parameters.AddWithValue("@Codigo", txtCodigo.Text);
                        Comando.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                        Comando.Parameters.AddWithValue("@Precio", txtPrecio.Text);
                        Comando.Parameters.AddWithValue("@Cantidad", txtCantidad.Text);
                        Comando.Parameters.AddWithValue("@Descripcion", rcDescripción.Text);
                        //---> Renderizamos la Consulta
                        Comando.ExecuteNonQuery();
                        //---> Mensaje en Pantalla de Confirmación
                        MessageBox.Show("Datos Registrados");
                        //---> Invocar el Método de Limpieza
                        LimpiarParámetros();
                        ActualizarTabla();
                    }
                    ConexionBD.Close();
                }
                //---> Indica el Error de la Consulta
                catch (Exception Error)
                {
                    //---> Mensaje en Pantalla del Error
                    //---> ToString() : Convierte el Valor a Texto
                    MessageBox.Show("El error esta en: " + Error.ToString());
                }

            }
        }
    }
}
