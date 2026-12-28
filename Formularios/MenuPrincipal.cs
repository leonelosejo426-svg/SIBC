using SIBC.SubFormularios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SIBC.Formularios
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnColillas_Click(object sender, EventArgs e)
        {
            SubImprimir_Colillas subColillas = new SubImprimir_Colillas();
            subColillas.ShowDialog();
            
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {

        }
    }
}
