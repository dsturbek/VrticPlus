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
    public partial class FrmEvidentiranjeZaposlenika : Form
    {
        public FrmEvidentiranjeZaposlenika()
        {
            InitializeComponent();
        }

        private void FrmEvidentiranjeZaposlenika_Load(object sender, EventArgs e)
        {
            prikaziZaposlenike();
        }
        private void prikaziZaposlenike()
        {
            List<Zaposlenik> listaZaposlenika = RepozitorijZaposlenik.DohvatiSveZaposlenike();
            dgvEvidencijaZaposlenika.DataSource = listaZaposlenika;

            dgvEvidencijaZaposlenika.Columns["ID"].DisplayIndex = 0;
            dgvEvidencijaZaposlenika.Columns["Ime"].DisplayIndex = 1;
            dgvEvidencijaZaposlenika.Columns["Prezime"].DisplayIndex = 2;
            dgvEvidencijaZaposlenika.Columns["DatumRodenja"].DisplayIndex = 3;
            dgvEvidencijaZaposlenika.Columns["KorisnickoIme"].DisplayIndex=4;
            dgvEvidencijaZaposlenika.Columns["Uloga"].DisplayIndex = 5;

            dgvEvidencijaZaposlenika.Columns["DatumRodenja"].HeaderText = "Datum rođenja";
            dgvEvidencijaZaposlenika.Columns["KorisnickoIme"].HeaderText = "Korisničko ime";
        }

        private void btnUredi_Click(object sender, EventArgs e)
        {
            if (dgvEvidencijaZaposlenika.SelectedRows.Count > 0)
            {
                Zaposlenik zaposlenik = (Zaposlenik)dgvEvidencijaZaposlenika.SelectedRows[0].DataBoundItem;

                FrmDodavanjeZaposlenika frmUredivanjeZaposlenika = new FrmDodavanjeZaposlenika(zaposlenik);
                frmUredivanjeZaposlenika.ShowDialog();
                prikaziZaposlenike();

            }
            else
            {
                MessageBox.Show("Molimo odaberite zaposlenika za uređivanje", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            FrmDodavanjeZaposlenika frmDodavanjeZaposlenika=new FrmDodavanjeZaposlenika();
            frmDodavanjeZaposlenika.ShowDialog();
            prikaziZaposlenike();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (dgvEvidencijaZaposlenika.SelectedRows.Count > 0)
            {
                var zaposlenik = (Zaposlenik)dgvEvidencijaZaposlenika.SelectedRows[0].DataBoundItem;

                var potvrda = MessageBox.Show($"Jeste li sigurni da želite obrisati zaposlenika {zaposlenik.Ime} {zaposlenik.Prezime}?",
                    "potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (potvrda == DialogResult.Yes) 
                { 
                    RepozitorijZaposlenik.ObrisiZaposlenike(zaposlenik.Id);

                    prikaziZaposlenike();
                }
            }
            else
            {
                MessageBox.Show("Molimo odaberite zaposlenika za brisanje","Greška",MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
                    

            

        }

        private void dgvEvidencijaZaposlenika_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
