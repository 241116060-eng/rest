using DevExpress.CodeParser;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DevExpress.Data.Utils.SafeProcess;
using static DevExpress.Utils.Drawing.Helpers.NativeMethods;

namespace rest
{
    internal class cRezervasyonlar
    {
        cGenel gnl = new cGenel();
        #region Fields
        private int _ID;
        private int _TableID;
        private int _ClientId;
        private DateTime _Date;
        private int _CleintCount;
        private string _Description;
        private int _AdditionId;
        #endregion

        #region Properties
        public int ID { get => _ID; set => _ID = value; }
        public int TableID { get => _TableID; set => _TableID = value; }
        public int ClientId { get => _ClientId; set => _ClientId = value; }
        public DateTime Date { get => _Date; set => _Date = value; }
        public int CleintCount { get => _CleintCount; set => _CleintCount = value; }
        public string Description { get => _Description; set => _Description = value; }
        public int AdditionId { get => _AdditionId; set => _AdditionId = value; } 
        #endregion

        public int getByClientIdFromRezervasyon(int tableId)
        {
            int cleintId = 0;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("select top 1 MUSTERIID From Tbl_rezervasyonlar where MASAID=@masaid order by MUSTERIID Desc", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                cmd.Parameters.Add("@masaid", SqlDbType.Int).Value = tableId;

                cleintId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                throw;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }
            return cleintId;
        }

        public bool rezervationclosed(int adisyonID)
        {
            bool result = false;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Update Tbl_rezervasyonlar set DURUM=1 Where ADISYONID=@adisyonid", con);
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                cmd.Parameters.Add("@adisyonid", SqlDbType.Int).Value = adisyonID;
                result = Convert.ToBoolean(cmd.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                throw;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }

            return result;
        }

        public void musteriIdGetirFromRezervasyon(ListView lv)
        {        
            lv.Items.Clear();
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand comm = new SqlCommand("Select Tbl_rezervasyonlar.MUSTERIID,(AD + SOYAD) as musteri from Tbl_rezervasyonlar inner join Tbl_musteriler on Tbl_rezervasyonlar.MUSTERIID=Tbl_musteriler.ID where Tbl_rezervasyonlar.DURUM=0", con);
          
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlDataReader dr = comm.ExecuteReader();
            int i = 0;
            while (dr.Read())
            {
                lv.Items.Add(dr["MUSTERIID"].ToString());
                lv.Items[i].SubItems.Add(dr["musteri"].ToString());
                i++;
            }
            dr.Close();
            con.Dispose();
            con.Close();
        }

        public void eskiRezervasyonlariGetir(ListView lv, int mId)
        {
            lv.Items.Clear();
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand comm = new SqlCommand("Select Tbl_rezervasyonlar.MUSTERIID,AD,SOYAD,ADISYONID,TARIH from Tbl_rezervasyonlar inner join Tbl_musteriler on Tbl_rezervasyonlar.MUSTERIID=Tbl_musteriler.ID  where Tbl_rezervasyonlar.MUSTERIID=@mId and Tbl_rezervasyonlar.DURUM=0 order by Tbl_rezervasyonlar.ID Desc", con);
            comm.Parameters.Add("mId", SqlDbType.Int).Value = mId;

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlDataReader dr = comm.ExecuteReader();
            int i = 0;
            while (dr.Read())
            {
                lv.Items.Add(dr["MUSTERIID"].ToString());
                lv.Items[i].SubItems.Add(dr["AD"].ToString());
                lv.Items[i].SubItems.Add(dr["SOYAD"].ToString());
                lv.Items[i].SubItems.Add(dr["TARIH"].ToString());
                lv.Items[i].SubItems.Add(dr["ADISYONID"].ToString());
                i++;
            }
            dr.Close();
            con.Dispose();
            con.Close();
        }

        public DateTime EnsonRezervasyonTarihi(int mId)
        {
            DateTime tar = new DateTime();
            tar = DateTime.Now;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand comm = new SqlCommand("Select TARIH from Tbl_rezervasyonlar where Tbl_rezervasyonlar.MUSTERIID=@mId and Tbl_rezervasyonlar.DURUM=1 order by Tbl_rezervasyonlar.ID Desc", con);
            comm.Parameters.Add("mId", SqlDbType.Int).Value = mId;

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            tar = Convert.ToDateTime(comm.ExecuteScalar());
            
            con.Dispose();
            con.Close();
            return tar;
        }

        public int acikRezervasyonSayisi()
        {
            int sonuc = 0;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand comm = new SqlCommand("Select count(*) from Tbl_rezervasyonlar where Tbl_rezervasyonlar.DURUM=0", con);

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            try
            {
                sonuc = Convert.ToInt32(comm.ExecuteNonQuery());
            }
            catch (Exception)
            {
                throw;
            }
            
            con.Dispose();
            con.Close();
            return sonuc;
        }

        public bool RezervasyonAcikmiKontrol(int mId)
        {
            bool result = false;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Select top 1 Tbl_rezervasyonlar.ID from Tbl_rezervasyonlar where MUSTERIID=@mID and DURUM=1 order by ID Desc ", con);
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                cmd.Parameters.Add("mID", SqlDbType.Int).Value = mId;
                result = Convert.ToBoolean(cmd.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                throw;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }

            return result;
        }

        public bool RezervasyonAc(cRezervasyonlar r)
        {
            bool result = false;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Insert into Tbl_rezervasyonlar (MUSTERIID,MASAID,ADISYONID,KISISAYISI,TARIH,ACIKLAMA,DURUM) values (@MUSTERIID,@MASAID,@ADISYONID,@KISISAYISI,@TARIH,@ACIKLAMA,1)", con);
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                cmd.Parameters.Add("MUSTERIID", SqlDbType.Int).Value = r._ClientId;
                cmd.Parameters.Add("MASAID", SqlDbType.Int).Value = r._TableID;
                cmd.Parameters.Add("ADISYONID", SqlDbType.Int).Value = r._AdditionId;
                cmd.Parameters.Add("KISISAYISI", SqlDbType.Int).Value = r._CleintCount;
                cmd.Parameters.Add("TARIH", SqlDbType.Date).Value = r._Date;
                cmd.Parameters.Add("ACIKLAMA", SqlDbType.VarChar).Value = r._Description;
                result = Convert.ToBoolean(cmd.ExecuteNonQuery());
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                throw;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }

            return result;
        }

        public int RezerveMasaIdGetir(int mId)
        {
            int sonuc = 0;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand comm = new SqlCommand("Select Tbl_rezervasyonlar.MASAID from Tbl_rezervasyonlar inner join Tbl_adisyonlar on Tbl_rezervasyonlar.ADISYONID=Tbl_adisyonlar.ID where (Tbl_rezervasyonlar.DURUM=1) and Tbl_adisyonlar.DURUM=0 and Tbl_rezervasyonlar.MUSTERIID=@mId", con);

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            try
            {
                comm.Parameters.Add("mId", SqlDbType.Int).Value = mId;
                sonuc = Convert.ToInt32(comm.ExecuteNonQuery());
            }
            catch (Exception)
            {
                throw;
            }

            con.Dispose();
            con.Close();
            return sonuc;
        }

    }
}
