using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data;
using MySql.Data.MySqlClient;

namespace FelvételiRendszer
{
    internal class EtteremvezetoHelper
    {
        public static List<JelentkezoListaItem> GetJelentkezok(string etterem)
        {
            List<JelentkezoListaItem> jelentkezok = new List<JelentkezoListaItem>();

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query ="SELECT id, nev FROM jelentkezo " + "WHERE etterem = @etterem " + "ORDER BY id ASC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@etterem", etterem);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            JelentkezoListaItem item = new JelentkezoListaItem();

                            item.Id = Convert.ToInt32(reader["id"]);
                            item.Nev = reader["nev"].ToString();

                            jelentkezok.Add(item);
                        }
                    }
                }
            }

            return jelentkezok;
        }


        public static SelectedJelentkezo GetJelentkezoData(int id)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, nev, email, telefonszam, jelDatum, etterem, statusz, munkakor, beoszthatosag, interjuIdopont, orientacioIdopont, orientaloSzemely, interjuztatoSzemely, munkaruha, megfelelt, egyeb FROM jelentkezo WHERE id = @id";

                using (MySqlCommand cmd =new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            SelectedJelentkezo jelentkezo = new SelectedJelentkezo();
                            jelentkezo.id = Convert.ToInt32(reader["id"]);
                            jelentkezo.nev = reader["nev"].ToString();
                            jelentkezo.email = reader["email"].ToString();
                            jelentkezo.telefonszam = reader["telefonszam"].ToString();
                            jelentkezo.jelDatum = Convert.ToDateTime(reader["jelDatum"]);
                            jelentkezo.etterem = reader["etterem"].ToString();
                            jelentkezo.statusz = reader["statusz"].ToString();
                            jelentkezo.munkakor = reader["munkakor"].ToString();
                            jelentkezo.beoszthatosag = reader["beoszthatosag"].ToString();
                            jelentkezo.interjuIdopont = reader.IsDBNull(reader.GetOrdinal("interjuIdopont")) ? (DateTime?)null : reader.GetDateTime("interjuIdopont");
                            jelentkezo.orientacioIdopont = reader.IsDBNull(reader.GetOrdinal("orientacioIdopont")) ? (DateTime?)null : reader.GetDateTime("orientacioIdopont");
                            jelentkezo.orientaloSzemely = reader["orientaloSzemely"].ToString();
                            jelentkezo.interjuztatoSzemely = reader["interjuztatoSzemely"].ToString();
                            jelentkezo.munkaruha = reader["munkaruha"].ToString();
                            jelentkezo.megfelelt = reader["megfelelt"].ToString();
                            jelentkezo.egyeb = reader["egyeb"].ToString();

                            return jelentkezo;
                        }
                    }
                }

                return null;
            }
        }

        public static int Adatmentés(
            int id,
            string nev,
            string email,
            string telefonszam,
            string etterem,
            string munkakor,
            string munkaruha,
            string beoszthatosag,
            string egyeb,
            DateTime jelentkezett,
            DateTime? interjuIdopont,
            DateTime? orientacioIdopont,
            string interjuztatoSzemely,
            string orientaloSzemely,
            string megfelelt,
            string statusz)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query = "UPDATE jelentkezo SET nev=@nev, email=@email, telefonszam=@telefonszam, jelDatum=@jelDatum, etterem=@etterem, statusz=@statusz, munkakor=@munkakor, beoszthatosag=@beoszthatosag, interjuIdopont=@interjuIdopont, orientacioIdopont=@orientacioIdopont, orientaloSzemely=@orientaloSzemely, interjuztatoSzemely=@interjuztatoSzemely, munkaruha=@munkaruha, megfelelt=@megfelelt, egyeb=@egyeb WHERE id = @id;";

                using (MySqlCommand cmd=new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nev", nev);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@telefonszam", telefonszam);

                    cmd.Parameters.AddWithValue("@jelDatum", jelentkezett);

                    cmd.Parameters.AddWithValue("@etterem", etterem);

                    cmd.Parameters.AddWithValue("@statusz", (object)statusz ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@munkakor", munkakor);

                    cmd.Parameters.AddWithValue("@beoszthatosag", (object)beoszthatosag ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@interjuIdopont", interjuIdopont.HasValue ? (object)interjuIdopont.Value : DBNull.Value);

                    cmd.Parameters.AddWithValue("@orientacioIdopont", orientacioIdopont.HasValue ? (object)orientacioIdopont.Value : DBNull.Value);

                    cmd.Parameters.AddWithValue("@orientaloSzemely", (object)orientaloSzemely ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@interjuztatoSzemely", (object)interjuztatoSzemely ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@munkaruha", (object)munkaruha ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@megfelelt", (object)megfelelt ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@egyeb", (object)egyeb ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@id", id);

                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<string> GetInterjuztato(string etterem)
        {
            List<string> nevek=new List<string>();
            using (MySqlConnection conn=Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT nev FROM felhasznalo WHERE etterem=@etterem AND interjuztathat=1";

                using (MySqlCommand cmd=new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@etterem", etterem);
                    using (MySqlDataReader reader=cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            nevek.Add(reader["nev"].ToString());
                        }
                    }
                }
            }

            return nevek;
        }

        public static List<DolgozoAdatok> GetDolgozok(string etterem)
        {
            List<DolgozoAdatok> dolgozok = new List<DolgozoAdatok>();

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query = "SELECT id, nev, interjuztathat, orientalhat FROM felhasznalo " + "WHERE etterem = @etterem ";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@etterem", etterem);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DolgozoAdatok item = new DolgozoAdatok();

                            item.Id = Convert.ToInt32(reader["id"]);
                            item.Nev = reader["nev"].ToString();
                            item.Interju = Convert.ToBoolean(reader["interjuztathat"]);
                            item.Orientacio = Convert.ToBoolean(reader["orientalhat"]);

                            dolgozok.Add(item);
                        }
                    }
                }
            }

            return dolgozok;
        }
    }
}
