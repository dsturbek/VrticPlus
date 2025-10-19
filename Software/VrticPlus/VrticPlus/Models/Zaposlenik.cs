using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VrticPlus.Models
{
    public class Zaposlenik:Osoba
    {
        public int ZaposlenikId { get; set; }
        public int OsobaId { get; set; }
        public string KorisnickoIme {  get; set; }
        public string Uloga { get; set; }
        [System.ComponentModel.Browsable(false)]
        public string Lozinka { get; set; }
    }
}
