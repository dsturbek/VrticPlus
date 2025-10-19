using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VrticPlus.Models
{
    public class Dijete:Osoba
    {
        public int OsobaId { get; set; }
        public int DijeteId { get; set; }
        public string ImeRoditelja { get; set; }
        public string PrezimeRoditelja { get; set; }
        public string KontaktPodaciRoditelja {  get; set; }
        public string Alergije {  get; set; }
        public bool TeskoceURazvoju { get; set; }
        public string Napomene {  get; set; }
        public string UpisanaSkupina { get; set; }
        public int BrojDanaPrisutnosti { get; set; }
    }
}
