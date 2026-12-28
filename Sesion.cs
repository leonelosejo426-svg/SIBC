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
            // TODO: esta línea de código carga datos en la tabla 'estadistica1DataSet.V_LotesenPergaminoSecoBodega' Puede moverla o quitarla según sea necesario.
            this.v_LotesenPergaminoSecoBodegaTableAdapter.Fill(this.estadistica1DataSet.V_LotesenPergaminoSecoBodega);

        }
    }
}
