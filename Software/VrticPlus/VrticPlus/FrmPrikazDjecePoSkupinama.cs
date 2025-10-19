using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VrticPlus.Models;
using VrticPlus.Repositories;

namespace VrticPlus
{
    public partial class FrmPrikazDjecePoSkupinama : Form
    {
        private List<Dijete> listaDjece;

        public FrmPrikazDjecePoSkupinama()
        {
            InitializeComponent();
        }

        private void FrmPrikazDjecePoSkupinama_Load(object sender, EventArgs e)
        {
            cmbSkupine.Items.Add("Svi");
            cmbSkupine.Items.Add("Jaslice");
            cmbSkupine.Items.Add("Mlađa");
            cmbSkupine.Items.Add("Srednja");
            cmbSkupine.Items.Add("Starija");
            cmbSkupine.SelectedIndex = 0;


        }

        private void cmbSkupine_SelectedIndexChanged(object sender, EventArgs e)
        {
            string odabranaSkupina=cmbSkupine.SelectedItem.ToString();
            List<Dijete> listaDjece;

            if(odabranaSkupina=="Svi")
            {
                listaDjece = RepozitorijDijete.DohvatiSvuDjecu();
            }
            else
            {
                listaDjece=RepozitorijDijete.DohvatiDjecuPoSkupini(odabranaSkupina);
            }

            dgvPrikazDjece.DataSource = listaDjece;

            dgvPrikazDjece.Columns["Id"].DisplayIndex = 0;
            dgvPrikazDjece.Columns["Ime"].DisplayIndex = 1;
            dgvPrikazDjece.Columns["Prezime"].DisplayIndex = 2;
            dgvPrikazDjece.Columns["DatumRodenja"].DisplayIndex = 3;
            dgvPrikazDjece.Columns["UpisanaSkupina"].DisplayIndex = 4;
            dgvPrikazDjece.Columns["BrojDanaPrisutnosti"].DisplayIndex = 5;
            dgvPrikazDjece.Columns["ImeRoditelja"].DisplayIndex = 6;
            dgvPrikazDjece.Columns["PrezimeRoditelja"].DisplayIndex = 7;
            dgvPrikazDjece.Columns["KontaktPodaciRoditelja"].DisplayIndex = 8;
            dgvPrikazDjece.Columns["Alergije"].DisplayIndex = 9;
            dgvPrikazDjece.Columns["TeskoceURazvoju"].DisplayIndex = 10;
            dgvPrikazDjece.Columns["Napomene"].DisplayIndex =11;

            dgvPrikazDjece.Columns["Id"].HeaderText = "ID";
            dgvPrikazDjece.Columns["DatumRodenja"].HeaderText = "Datum Rođenja";
            dgvPrikazDjece.Columns["UpisanaSkupina"].HeaderText = "Skupina";
            dgvPrikazDjece.Columns["BrojDanaPrisutnosti"].HeaderText = "Broj pristunih dana";
            dgvPrikazDjece.Columns["ImeRoditelja"].HeaderText = "Ime Roditelja";
            dgvPrikazDjece.Columns["PrezimeRoditelja"].HeaderText = "Prezime Roditelja";
            dgvPrikazDjece.Columns["KontaktPodaciRoditelja"].HeaderText = "Kontakt podaci";
            dgvPrikazDjece.Columns["TeskoceURazvoju"].HeaderText = "Teškoće u razvoju" ;

        }

        private void btnOznaci_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvPrikazDjece.Rows)
            {
                row.Selected = true;
            }
        }

        private void btnOdznaci_Click(object sender, EventArgs e)
        {
            dgvPrikazDjece.ClearSelection();
        }

        private void btnGeneriranjeSkupina_Click(object sender, EventArgs e)
        {
            string odabranaSkupina=cmbSkupine.SelectedItem.ToString();
            List<Dijete> djecaZaGeneriranje;

            if(odabranaSkupina=="Svi")
            {
                djecaZaGeneriranje = RepozitorijDijete.DohvatiSvuDjecu();
            }
            else
            {
                djecaZaGeneriranje=RepozitorijDijete.DohvatiDjecuPoSkupini(odabranaSkupina);
            }

            FrmGeneriranjeUplatnice frmGeneriranjeUplatnice = new FrmGeneriranjeUplatnice(djecaZaGeneriranje);
            frmGeneriranjeUplatnice.ShowDialog();
        }

        private void btnGeneriranjeOznaceni_Click(object sender, EventArgs e)
        {
            if (dgvPrikazDjece.SelectedRows.Count == 0)
            {
                MessageBox.Show("Molimo označite barem jedno dijete za generiranje uplatnice.",
                "Greška",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;

            }

            
            List<Dijete> oznacenaDjeca=new List<Dijete>();
            foreach(DataGridViewRow row in dgvPrikazDjece.SelectedRows)
            {
                oznacenaDjeca.Add((Dijete)row.DataBoundItem);
            }

            

            FrmGeneriranjeUplatnice frmGeneriranjeUplatnice = new FrmGeneriranjeUplatnice(oznacenaDjeca);
            frmGeneriranjeUplatnice.ShowDialog();
        }

        
    }
}
 