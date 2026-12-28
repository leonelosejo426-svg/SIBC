using SIBC.Conexion;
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

namespace SIBC.Formularios
{
    public partial class SPeriodoDeCosecha : Form
    {

        private readonly bool esInicioSesion;

        public SPeriodoDeCosecha(bool desdeLogin = true)
        {

            InitializeComponent();
            esInicioSesion = desdeLogin;
        }

        private void SPeriodoDeCosecha_Load(object sender, EventArgs e)
        {
            CargarCosechas();
        }

        private void CargarCosechas()
        {
            SqlConnection con = null;
            try
            {
                con = ConexionBD.ObtenerConexion();

                string query = "SELECT CDPERIODO, DSPERIODO FROM dbo.tblPeriodos ORDER BY CDPERIODO ASC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCosecha.DataSource = dt;
                cmbCosecha.ValueMember = "CDPERIODO";
                cmbCosecha.DisplayMember = "DSPERIODO";

                if (Sesion.PeriodoActual != 0)
                {
                    cmbCosecha.SelectedValue = Sesion.PeriodoActual;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las cosechas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionBD.CerrarConexion(con);
            }
        }

        private void btnContinuar_Click(object sender, EventArgs e)
        {
            if (cmbCosecha.SelectedValue == null || Convert.ToInt32(cmbCosecha.SelectedValue) == 0)
            {
                MessageBox.Show("Debe seleccionar un período de cosecha.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Sesion.PeriodoActual = Convert.ToInt32(cmbCosecha.SelectedValue);
            Sesion.NombreCosechaActual = cmbCosecha.Text;

            if (esInicioSesion)
            {
                this.Hide();
                // <-- AJUSTAR: Pon el nombre exacto de tu formulario de Menú Principal (ej. MenuPrincipal)
                MenuPrincipal menu = new MenuPrincipal();
                menu.FormClosed += (s, args) => this.Close();
                menu.Show();
            }
            else
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (esInicioSesion)
            {
                Sesion.PeriodoActual = 0;
                Application.Exit();
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
    }
}
