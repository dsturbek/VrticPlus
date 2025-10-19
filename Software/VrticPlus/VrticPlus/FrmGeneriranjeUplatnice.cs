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
    public partial class FrmGeneriranjeUplatnice : Form
    {
        private readonly List<Dijete> djecaZaUplatnice;
        private readonly List<Uplatnica> listaUplatnica;
        public FrmGeneriranjeUplatnice(List<Dijete> djeca)
        {
            InitializeComponent();
            djecaZaUplatnice = djeca;
            listaUplatnica = new List<Uplatnica>();
        }

        private void FrmGeneriranjeUplatnice_Load(object sender, EventArgs e)
        {
            foreach(var dijete in djecaZaUplatnice)
            {
                float cijena = 0f;

                if(dijete.UpisanaSkupina.Equals("Jaslice"))
                {
                    if (dijete.TeskoceURazvoju)
                        cijena = 92f;
                    else
                        cijena = 119f;
                }
                else
                {
                    if (dijete.TeskoceURazvoju)
                        cijena = 66f;
                    else
                        cijena = 92f;
                }

                int brojDanaBolesti = 31 - dijete.BrojDanaPrisutnosti;

                float ukupnaCijena = cijena - (brojDanaBolesti * 1f);

                var uplatnica = new Uplatnica
                {
                    ImeDijete = dijete.Ime,
                    PrezimeDijete = dijete.Prezime,
                    DijeteID=dijete.Id,
                    Iznos = ukupnaCijena,
                    DatumGeneriranja = DateTime.Now,
                    UpisanaSkupina = dijete.UpisanaSkupina,
                    BrojDanaPrisutnosti = dijete.BrojDanaPrisutnosti
                  
                };

                listaUplatnica.Add(uplatnica);
            }

            dgvPrikazUplatnica.DataSource = listaUplatnica;

            dgvPrikazUplatnica.Columns["Id"].Visible = false;
            dgvPrikazUplatnica.Columns["DijeteId"].Visible = false;

            dgvPrikazUplatnica.Columns["ImeDijete"].DisplayIndex = 0;
            dgvPrikazUplatnica.Columns["PrezimeDijete"].DisplayIndex = 1;
            dgvPrikazUplatnica.Columns["UpisanaSkupina"].DisplayIndex = 2;
            dgvPrikazUplatnica.Columns["BrojDanaPrisutnosti"].DisplayIndex = 3;
            dgvPrikazUplatnica.Columns["Iznos"].DisplayIndex = 4;
            dgvPrikazUplatnica.Columns["DatumGeneriranja"].DisplayIndex = 5;

            dgvPrikazUplatnica.Columns["ImeDijete"].HeaderText = "Ime";
            dgvPrikazUplatnica.Columns["PrezimeDijete"].HeaderText = "Prezime";
            dgvPrikazUplatnica.Columns["UpisanaSkupina"].HeaderText = "Skupina";
            dgvPrikazUplatnica.Columns["BrojDanaPrisutnosti"].HeaderText = "Broj prisutnih dani";
            dgvPrikazUplatnica.Columns["DatumGeneriranja"].HeaderText = "Datum";
        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            foreach (var uplatnica in listaUplatnica)
            {
                RepozitorijUplatnica.DodajUplatnicu(uplatnica);
            }

            MessageBox.Show("Sve uplatnice su uspješno spremljene!",
                "Obavijest",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );
            this.Close();
        }

        private void btnIspisi_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        
    }
}
