using DBLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VrticPlus.Models;

namespace VrticPlus.Repositories
{
    public class RepozitorijUplatnica
    {
        public static void DodajUplatnicu(Uplatnica uplatnica)
        {
            string sql = $@"
    INSERT INTO Uplatnica 
    (DijeteID, Iznos, DatumGeneriranja, UpisanaSkupina, BrojDanaPrisutnosti)
    VALUES
    ('{uplatnica.DijeteID}', 
     '{uplatnica.Iznos}', 
     '{uplatnica.DatumGeneriranja:yyyy-MM-dd}',
     '{uplatnica.UpisanaSkupina}', 
     '{uplatnica.BrojDanaPrisutnosti}')";

            DB.OpenConnection();
            DB.ExecuteCommand(sql);
            DB.CloseConnection();
        }
    }
}
