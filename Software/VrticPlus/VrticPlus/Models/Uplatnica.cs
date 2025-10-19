using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VrticPlus.Models
{
    public class Uplatnica
    {
        public int ID { get; set; }
        public int DijeteID { get; set; }
        public double Iznos { get; set; }
        public DateTime DatumGeneriranja { get; set; }
        public string UpisanaSkupina { get; set; }
        public int BrojDanaPrisutnosti { get; set; }

        public string ImeDijete {  get; set; }
        public string PrezimeDijete { get; set; }

    }
}
