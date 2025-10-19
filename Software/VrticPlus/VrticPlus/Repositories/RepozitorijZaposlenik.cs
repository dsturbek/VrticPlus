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
    public class RepozitorijZaposlenik
    {
        public static List<Zaposlenik> DohvatiSveZaposlenike()
        {
            var zaposlenici = new List<Zaposlenik>();

            string sql = @"SELECT o.ID, o.Ime, o.Prezime, o.DatumRodenja, z.KorisnickoIme, z.Uloga
               FROM Osoba o
               JOIN Zaposlenik z ON o.ID = z.ID";
            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);
            while (reader.Read())
            {
                Zaposlenik zaposlenik = KreirajZaposlenika(reader);
                zaposlenici.Add(zaposlenik);
            }
            reader.Close();
            DB.CloseConnection();
            return zaposlenici;
        }

        public static void DodajNovogZaposlenika(Zaposlenik zaposlenik)
        {
            string sql = $"INSERT INTO Osoba (Ime, Prezime, DatumRodenja) " +
                      $"VALUES ('{zaposlenik.Ime}', '{zaposlenik.Prezime}', '{zaposlenik.DatumRodenja:yyyy-MM-dd}')";

            DB.OpenConnection();
            DB.ExecuteCommand(sql);

            string sqlDohvacanjeID= "SELECT IDENT_CURRENT('Osoba') AS NoviID";
            var reader = DB.GetDataReader(sqlDohvacanjeID);
            int osobaId = -1;
            if (reader.Read())
            {
                osobaId = Convert.ToInt32(reader["NoviID"]);
            }
            reader.Close();

            string sqlZaposlenik = $"INSERT INTO Zaposlenik (ID, KorisnickoIme, Lozinka, Uloga) " +
                                   $"VALUES ({osobaId}, '{zaposlenik.KorisnickoIme}', '{zaposlenik.Lozinka}', '{zaposlenik.Uloga}')";
            DB.ExecuteCommand(sqlZaposlenik);
            DB.CloseConnection();
          
        }

        public static void AzurirajZaposlenike(Zaposlenik zaposlenik)
        {
            DB.OpenConnection();
            string sqlOsoba= $"UPDATE Osoba SET " +
                      $"Ime = '{zaposlenik.Ime}', " +
                      $"Prezime = '{zaposlenik.Prezime}', " +
                      $"DatumRodenja = '{zaposlenik.DatumRodenja:yyyy-MM-dd}' " +
                      $"WHERE ID = {zaposlenik.Id}";
            DB.ExecuteCommand (sqlOsoba);

            string sqlZaposlenik= $"UPDATE Zaposlenik SET " +
                           $"KorisnickoIme = '{zaposlenik.KorisnickoIme}', " +
                           $"Lozinka = '{zaposlenik.Lozinka}', " +
                           $"Uloga = '{zaposlenik.Uloga}' " +
                           $"WHERE ID = {zaposlenik.Id}";
            DB.ExecuteCommand(sqlZaposlenik);
            DB.CloseConnection();
        }

        public static void ObrisiZaposlenike(int id)
        {
            string sqlZaposlenik= $"DELETE FROM Zaposlenik WHERE ID = {id}";

            DB.OpenConnection();
            DB.ExecuteCommand (sqlZaposlenik);
            string sqlOsoba= $"DELETE FROM Osoba WHERE ID = {id}";
            DB.ExecuteCommand (sqlOsoba);
            DB.CloseConnection();
        }

        private static Zaposlenik KreirajZaposlenika(SqlDataReader reader)
        {
            int id = int.Parse(reader["ID"].ToString());
            string ime = reader["Ime"].ToString();
            string prezime = reader["Prezime"].ToString() ;
            DateTime datumRodenja = Convert.ToDateTime(reader["DatumRodenja"].ToString());
            string uloga = reader["Uloga"].ToString() ;
            string korisnickoIme = reader["KorisnickoIme"].ToString() ;


            var zaposelnik = new Zaposlenik
            {
                Id = id,
                Ime = ime,
                Prezime = prezime,
                DatumRodenja=datumRodenja,
                Uloga=uloga,
                KorisnickoIme=korisnickoIme
            };
            return zaposelnik;
        }

       


    }
}
