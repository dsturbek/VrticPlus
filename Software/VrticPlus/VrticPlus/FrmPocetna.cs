using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VrticPlus
{
    public partial class FrmPocetna : Form
    {
        public FrmPocetna()
        {
            InitializeComponent();
        }

        private void btnEvidentiranjeZaposlenika_Click(object sender, EventArgs e)
        {
            FrmEvidentiranjeZaposlenika frmEvidentiranjeZaposlenika=new FrmEvidentiranjeZaposlenika();
            frmEvidentiranjeZaposlenika.ShowDialog();
        }

        private void btnGeneriranjeUplatnice_Click(object sender, EventArgs e)
        {
            FrmPrikazDjecePoSkupinama frmPrikazDjecePoSkupinama=new FrmPrikazDjecePoSkupinama();
            frmPrikazDjecePoSkupinama.ShowDialog();
        }

        private void FrmPocetna_Load(object sender, EventArgs e)
        {

        }

        private void pblogo_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
