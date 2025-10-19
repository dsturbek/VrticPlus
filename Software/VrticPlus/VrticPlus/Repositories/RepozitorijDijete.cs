using DBLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VrticPlus.Models;

namespace VrticPlus.Repositories
{
    public class RepozitorijDijete
    {
        public static List<Dijete> DohvatiDjecuPoSkupini(string skupina)
        {
            var listaDjece = new List<Dijete>();

            string sql = $@"
                SELECT 
                    o.ID, 
                    o.Ime, 
                    o.Prezime, 
                    o.DatumRodenja, 
                    d.UpisanaSkupina, 
                    d.BrojDanaPrisutnosti,d.ImeRoditelja,d.PrezimeRoditelja,d.KontaktPodaciRoditelja,
                d.Alergije,d.TeskoceURazvoju,d.Napomene
                FROM Dijete d
                JOIN Osoba o ON d.ID = o.ID
                WHERE d.UpisanaSkupina = '{skupina}'";

            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);
            while (reader.Read())
            {
                Dijete dijete = KreirajDijete(reader);
                listaDjece.Add(dijete);
            }
            reader.Close();
            DB.CloseConnection();
            return listaDjece;
        }

        public static List<Dijete> DohvatiSvuDjecu()
        {
            var listaDjece=new List<Dijete>();

            string sql = @"
                SELECT o.ID, o.Ime, o.Prezime, o.DatumRodenja, d.UpisanaSkupina, 
                d.BrojDanaPrisutnosti,d.ImeRoditelja,d.PrezimeRoditelja,d.KontaktPodaciRoditelja,
                d.Alergije,d.TeskoceURazvoju,d.Napomene
                FROM Dijete d
                JOIN Osoba o ON d.ID = o.ID
                ";

            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);
            while (reader.Read())
            {
                Dijete dijete = KreirajDijete(reader);
                listaDjece.Add(dijete);
            }
            reader.Close();
            DB.CloseConnection();
            return listaDjece;
        }
       

        private static Dijete KreirajDijete(SqlDataReader reader)
        {
            int id = int.Parse(reader["ID"].ToString());
            string ime = reader["Ime"].ToString();
            string prezime = reader["Prezime"].ToString();
            DateTime datumRodenja = Convert.ToDateTime(reader["DatumRodenja"].ToString());
            string upisanaSkupina = reader["UpisanaSkupina"].ToString();
            int brojDanaPrisutnosti = int.Parse(reader["BrojDanaPrisutnosti"].ToString());
            string imeRoditelja = reader["ImeRoditelja"].ToString();
            string prezimeRoditelja = reader["PrezimeRoditelja"].ToString();
            string kontaktPodaciRoditelja = reader["KontaktPodaciRoditelja"].ToString();
            string alergije = reader["Alergije"].ToString();
            bool teskoceURazvoju = Convert.ToBoolean(reader["TeskoceURazvoju"]);
            string napomene = reader["Napomene"].ToString();

            var dijete = new Dijete
            {
                Id = id,
                Ime = ime,
                Prezime = prezime,
                DatumRodenja = datumRodenja,
                UpisanaSkupina = upisanaSkupina,
                BrojDanaPrisutnosti = brojDanaPrisutnosti,
                ImeRoditelja = imeRoditelja,
                PrezimeRoditelja = prezimeRoditelja,
                KontaktPodaciRoditelja = kontaktPodaciRoditelja,
                Alergije = alergije,
                TeskoceURazvoju = teskoceURazvoju,
                Napomene = napomene
            };

            return dijete;
        }



    }
}
