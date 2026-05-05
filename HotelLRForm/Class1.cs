using System;
using System.Data;
using System.Data.SqlClient;

public class Baza
{
    private string konekcijaString = @"Server=DESKTOP-N5MVTFJ\SQLEXPRESS;Database=lukar;Trusted_Connection=True;";

    private SqlConnection GetConnection()
    {
        return new SqlConnection(konekcijaString);
    }

    // ================== GENERIČKA METODA ZA IZVRŠAVANJE SP ==================
    private int IzvrsiKomandu(SqlCommand cmd)
    {
        try
        {
            using (SqlConnection conn = GetConnection())
            {
                cmd.Connection = conn;
                conn.Open();

                SqlParameter returnValue = new SqlParameter();
                returnValue.Direction = ParameterDirection.ReturnValue;
                cmd.Parameters.Add(returnValue);

                cmd.ExecuteNonQuery();

                return returnValue.Value == DBNull.Value
                    ? 0
                    : Convert.ToInt32(returnValue.Value);
            }
        }
        catch (Exception ex)
        {
            return -2;
        }
    }

    // ================== KORISNIK ==================
    public string ProveraKorisnika(string ime, string pass)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("provera_korisnika", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ime", ime);
            cmd.Parameters.AddWithValue("@pass", pass);

            conn.Open();

            object result = cmd.ExecuteScalar();

            return result != null ? result.ToString() : null;
        }
    }

    public int UnosKorisnika(string ime, string pass, string uloga)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("unos_korisnika", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ime", ime);
            cmd.Parameters.AddWithValue("@pass", pass);
            cmd.Parameters.AddWithValue("@uloga", uloga);

            SqlParameter returnValue = new SqlParameter();
            returnValue.Direction = ParameterDirection.ReturnValue;
            cmd.Parameters.Add(returnValue);

            conn.Open();
            cmd.ExecuteNonQuery();

            return (int)returnValue.Value;
        }
    }
    public int IzmenaKorisnika(int id, string novoIme, string novPass)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("izmena_korisnika", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@novo_ime", novoIme);
            cmd.Parameters.AddWithValue("@nov_pass", novPass);

            return IzvrsiKomandu(cmd);
        }
    }
    public int BrisanjeKorisnika(int id)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("brisanje_korisnika", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id", id);

            return IzvrsiKomandu(cmd);
        }
    }

    public int IzmenaLozinke(int id, string novPass)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("izmena_lozinke_korisnika", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nov_pass", novPass);

            return IzvrsiKomandu(cmd);
        }
    }

    public DataTable PrikazKorisnika()
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlDataAdapter da = new SqlDataAdapter("prikaz_korisnika", conn);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    // ================== SOBA ==================
    public int UnosSobe(int klasa, int prima)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("unos_sobe", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@soba_klasa", klasa);
            cmd.Parameters.AddWithValue("@soba_prima", prima);

            return IzvrsiKomandu(cmd);
        }
    }

    public int BrisanjeSobe(int id)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("brisanje_sobe", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@soba_id", id);

            return IzvrsiKomandu(cmd);
        }
    }

    public int IzmenaSobe(int id, int klasa, int prima)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("izmena_sobe", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@soba_id", id);
            cmd.Parameters.AddWithValue("@soba_klasa", klasa);
            cmd.Parameters.AddWithValue("@soba_prima", prima);

            return IzvrsiKomandu(cmd);
        }
    }

    public DataTable PrikazSoba()
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlDataAdapter da = new SqlDataAdapter("prikaz_soba", conn);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
    public DataTable SlobodneSobe(DateTime od, DateTime _do)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlDataAdapter da = new SqlDataAdapter("slobodne_sobe", conn);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            da.SelectCommand.Parameters.AddWithValue("@datum_od", od);
            da.SelectCommand.Parameters.AddWithValue("@datum_do", _do);

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    // ================== GOST ==================
    public int UnosGosta(int sobaId, DateTime od, DateTime _do)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("unos_gosta", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@soba_id", sobaId);
            cmd.Parameters.AddWithValue("@datum_od", od);
            cmd.Parameters.AddWithValue("@datum_do", _do);

            return IzvrsiKomandu(cmd);
        }
    }

    public int BrisanjeGosta(int gostId)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("brisanje_gosta", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@gost_id", gostId);

            return IzvrsiKomandu(cmd);
        }
    }

    public int IzmenaGosta(int gostId, int sobaId, DateTime od, DateTime _do)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("izmena_gosta", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@gost_id", gostId);
            cmd.Parameters.AddWithValue("@soba_id", sobaId);
            cmd.Parameters.AddWithValue("@datum_od", od);
            cmd.Parameters.AddWithValue("@datum_do", _do);

            return IzvrsiKomandu(cmd);
        }
    }

    public DataTable PrikazGost()
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlDataAdapter da = new SqlDataAdapter("prikaz_gost", conn);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    // ================== DUGOVANJE ==================
    public int UnosDugovanja(int gostId, int otplaceno)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("unos_dugovanja", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@gost_id", gostId);
            cmd.Parameters.AddWithValue("@otplaceno", otplaceno);

            return IzvrsiKomandu(cmd);
        }
    }

    public int BrisanjeDugovanja(int id)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("brisanje_dugovanja", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@dugovanje_id", id);

            return IzvrsiKomandu(cmd);
        }
    }

    public int IzmenaDugovanja(int id, int gostId, int sobaId, int ukupno, int otplaceno)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("izmena_dugovanja", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@dugovanje_id", id);
            cmd.Parameters.AddWithValue("@gost_id", gostId);
            cmd.Parameters.AddWithValue("@soba_id", sobaId);
            cmd.Parameters.AddWithValue("@ukupno", ukupno);
            cmd.Parameters.AddWithValue("@otplaceno", otplaceno);

            return IzvrsiKomandu(cmd);
        }
    }
    public int BrojGostijuUSobi(int sobaId)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand(@"
            SELECT COUNT(*) 
            FROM gost 
            WHERE soba_id = @id", conn);

            cmd.Parameters.AddWithValue("@id", sobaId);

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
    }
    public DataTable PrikazDugovanja()
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlDataAdapter da = new SqlDataAdapter("prikaz_dugovanje", conn);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
    public int IzracunajDug(int sobaId, DateTime od, DateTime _do)
    {
        using (SqlConnection conn = GetConnection())
        {
            SqlCommand cmd = new SqlCommand(@"
            SELECT soba_klasa 
            FROM soba 
            WHERE soba_id = @id", conn);

            cmd.Parameters.AddWithValue("@id", sobaId);

            conn.Open();

            object result = cmd.ExecuteScalar();

            if (result == null)
                return -1; // soba ne postoji

            int klasa = Convert.ToInt32(result);

            // sigurnija računica datuma
            int dana = (_do - od).Days;
            if (dana <= 0)
                dana = 1;

            // cena po klasi (možeš kasnije menjati)
            int cenaPoKlasi;

            switch (klasa)
            {
                case 1: cenaPoKlasi = 1000; break;
                case 2: cenaPoKlasi = 2000; break;
                case 3: cenaPoKlasi = 3000; break;
                default: cenaPoKlasi = 1000; break;
            }

            return dana * cenaPoKlasi;
        }
    }
}