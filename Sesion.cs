using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SIBC
{
    public partial class Sesion : Form
    {
        public Sesion()
        {
            InitializeComponent();
        }

        private void Sesion_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Conexion al Servidor SRV-SQL01-BC\\BENCAFEDBSRV realizada con exito", "Microsoft Access", MessageBoxButtons.OK, MessageBoxIcon.Information);


            txtUsuario.MaxLength = 20;
            txtContraseña.MaxLength = 20;

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
