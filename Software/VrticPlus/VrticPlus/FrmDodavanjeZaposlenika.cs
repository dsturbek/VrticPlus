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
    public partial class FrmDodavanjeZaposlenika : Form
    {
        private readonly Zaposlenik zaposlenikUredivanje;
        public FrmDodavanjeZaposlenika()
        {
            InitializeComponent();
            
        }

        public FrmDodavanjeZaposlenika(Zaposlenik zaposlenik) : this()
        {
            zaposlenikUredivanje = zaposlenik;
            txtIme.Text = zaposlenik.Ime;
            txtPrezime.Text = zaposlenik.Prezime;
            dtpDatumRodenja.Value=zaposlenik.DatumRodenja;
            txtKorisnickoIme.Text = zaposlenik.KorisnickoIme;
            txtLozinka.Text=zaposlenik.Lozinka;
            cmbUloge.SelectedItem = zaposlenik.Uloga;
        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIme.Text)|| 
                string.IsNullOrWhiteSpace(txtPrezime.Text)||
                string.IsNullOrWhiteSpace(txtKorisnickoIme.Text)||
                string.IsNullOrWhiteSpace(txtLozinka.Text)||
                cmbUloge.SelectedItem == null)
            {
                MessageBox.Show("Molimo popunite sva polja.");
                return;
            }

            if (zaposlenikUredivanje==null)
            {

                var noviZaposlenik = new Zaposlenik
                {
                    Ime = txtIme.Text,
                    Prezime = txtPrezime.Text,
                    DatumRodenja = dtpDatumRodenja.Value,
                    KorisnickoIme = txtKorisnickoIme.Text,
                    Lozinka = txtLozinka.Text,
                    Uloga = cmbUloge.SelectedItem.ToString()
                };


                RepozitorijZaposlenik.DodajNovogZaposlenika(noviZaposlenik);
            }
            else
            {
                zaposlenikUredivanje.Ime= txtIme.Text;
                zaposlenikUredivanje.Prezime= txtPrezime.Text;
                zaposlenikUredivanje.DatumRodenja= dtpDatumRodenja.Value;
                zaposlenikUredivanje.KorisnickoIme= txtKorisnickoIme.Text;
                zaposlenikUredivanje.Lozinka= txtLozinka.Text;
                zaposlenikUredivanje.Uloga= cmbUloge.SelectedItem.ToString();

                RepozitorijZaposlenik.AzurirajZaposlenike(zaposlenikUredivanje);
            }
                this.Close();
        }

        private void btnOdustani_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPrezime_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLozinka_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtIme_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
