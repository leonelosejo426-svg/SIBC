using SIBC.Conexion;
using SIBC.Formularios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SIBC
{
    public partial class Sesion : Form
    {
        public static string UsuarioActual = string.Empty;
        public static string NombreCompletoActual = string.Empty;
        public static int PeriodoActual = 0;
        public static string NombreCosechaActual = string.Empty;



  

        public Sesion()
        {
            InitializeComponent();
        }

        private void Sesion_Load(object sender, EventArgs e)
        {
            txtUsuario.TabIndex = 0;
            txtContraseña.TabIndex = 1;
            btnSesion.TabIndex = 2;
            btnSalir.TabIndex = 3;

            if (ConexionBD.ProbarConexion(out string error))
            {
                MessageBox.Show(
                    "Conexión al Servidor SRV-SQL01-BC\\BENCAFEDBSRV realizada con éxito.",
                    "Microsoft Access",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Abre tu formulario principal (MenuPrincipal o Form1)
              
            }
            else
            {
                MessageBox.Show(
                    "No se pudo conectar al servidor de base de datos.\n\nDetalle técnico:\n" + error,
                    "Error de Conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                // Cierra la aplicación limpiamente si no hay red o el servidor está apagado
                Application.Exit();
            }




            

            txtUsuario.MaxLength = 20;
            txtContraseña.MaxLength = 20;

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            

            if (MessageBox.Show("Esta seguro en salir?", "Confirmar salida", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void btnSesion_Click(object sender, EventArgs e)
        {
            string userID = txtUsuario.Text.Trim();
            string pwd = txtContraseña.Text; // <-- Sin .Trim() por si la contraseña tiene espacios válidos

            if (string.IsNullOrEmpty(userID) || string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection con = null;

            try
            {
                con = ConexionBD.ObtenerConexion();

                // 1. Verificamos si la tabla usa encriptación
                bool estaEncriptado = false;
                using (SqlCommand cmdCheck = new SqlCommand("SELECT TOP 1 Checked FROM dbo.Usuarios", con))
                {
                    object result = cmdCheck.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        estaEncriptado = Convert.ToBoolean(result);
                    }
                }

                string userBuscar = estaEncriptado ? ConexionBD.EncryptText(userID) : userID;
                string pwdBuscar = estaEncriptado ? ConexionBD.EncryptText(pwd) : pwd;

                // 2. Buscamos el usuario
                string query = "SELECT UserId, [PassWord], Checked FROM dbo.Usuarios WHERE UserId = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userBuscar);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            System.Media.SystemSounds.Beep.Play();
                            MessageBox.Show("Usuario no registrado, Intente de Nuevo", "Intente de Nuevo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtUsuario.Focus();
                            txtUsuario.SelectAll();
                            return;
                        }

                        // Verificamos si este usuario específico tiene Checked activado
                        bool filaEncriptada = reader["Checked"] != DBNull.Value && Convert.ToBoolean(reader["Checked"]);
                        if (filaEncriptada != estaEncriptado)
                        {
                            pwdBuscar = filaEncriptada ? ConexionBD.EncryptText(pwd) : pwd;
                        }

                        // .TrimEnd(' ') elimina solo los espacios vacíos que SQL Server agrega si la columna es tipo char(20)
                        // sin borrar otros caracteres de control que genere la encriptación
                        string pwdBD = reader["PassWord"].ToString().TrimEnd(' ');
                        string pwdComparar = pwdBuscar.TrimEnd(' ');

                        if (pwdBD != pwdComparar)
                        {
                            System.Media.SystemSounds.Beep.Play();
                            MessageBox.Show($"Contraseña no válida, {userID}\nTrate de Nuevo", "Ooops", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtContraseña.Clear();
                            txtContraseña.Focus();
                            return;
                        }

                        // ¡Inicio de sesión exitoso!
                        UsuarioActual = userID;
                        txtUsuario.Clear();
                        txtContraseña.Clear();

                        this.Hide();
                        SPeriodoDeCosecha menu = new SPeriodoDeCosecha(); // <-- Pon aquí el nombre de tu formulario Menú
                        menu.FormClosed += (s, args) => this.Close();
                        menu.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar sesión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionBD.CerrarConexion(con);
            }
        }

        private void btnSesion_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
          
        }

        private void txtContraseña_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Evita el sonido de "ding" de Windows
                btnSesion.PerformClick();
            }
        }
    }
}
