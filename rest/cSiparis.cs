using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rest
{
    internal class cSiparis
    {
        cGenel gnl = new cGenel();
        #region Fields
        private int _Id;
        private int _adisyonId;
        private int _urunId;
        private int _adet;
        private int _masaId; 
        #endregion

        #region Properties
        public int Id { get => _Id; set => _Id = value; }
        public int AdisyonId { get => _adisyonId; set => _adisyonId = value; }
        public int UrunId { get => _urunId; set => _urunId = value; }
        public int Adet { get => _adet; set => _adet = value; }
        public int MasaId { get => _masaId; set => _masaId = value; } 
        #endregion

        public void getByOrder(ListView lv, int AdisyonId)
        {
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Select URUNADI,FIYAT,Tbl_satislar.ID,Tbl_satislar.URUNID,Tbl_satislar.ADET From Tbl_satislar Inner Join Tbl_urunler on Tbl_satislar.URUNID=Tbl_urunler.ID Where ADİSYONID=4=@AdisyonId", con);
            SqlDataReader dr = null;
            cmd.Parameters.Add("@AdisyonId", SqlDbType.Int).Value = AdisyonId;
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                dr = cmd.ExecuteReader();
                int sayac = 0;
                while (dr.Read())
                {
                    lv.Items.Add(dr["URUNADI"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["ADET"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["URUNADI"].ToString());
                    lv.Items[sayac].SubItems.Add(Convert.ToString(Convert.ToDecimal(dr["FIYAT"]) * Convert.ToDecimal(dr["ADET"])));
                    lv.Items[sayac].SubItems.Add(dr["ID"].ToString());

                    sayac++;
                }
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
            }
            finally
            {
                if (dr != null)
                {
                    dr.Close();
                }
                if (con != null)
                {
                    con.Dispose();
                    con.Close();
                }
                
            }
        }
        public bool setSaveOrder(cSiparis Bilgiler)
        {
            bool sonuc = false;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Insert Into Tbl_satislar(ADİSYONID,URUNID,MASAID,ADET) Values(@AdisyonNo,@UrunId,@masaId,@Adet)", con);
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("@AdisyonNo", SqlDbType.Int).Value = Bilgiler._adisyonId;
                cmd.Parameters.Add("@UrunId", SqlDbType.Int).Value = Bilgiler._urunId;
                cmd.Parameters.Add("@masaId", SqlDbType.Int).Value = Bilgiler._masaId;
                cmd.Parameters.Add("@Adet", SqlDbType.Int).Value = Bilgiler._adet;
                sonuc = Convert.ToBoolean(cmd.ExecuteNonQuery());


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
            return sonuc;
        }
        public void setDeleteOrder(int satisID)
        {
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Delete From Tbl_satislar Where ID=@SatisID", con);

            cmd.Parameters.Add("@SatisID", SqlDbType.Int).Value = satisID;
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            cmd.ExecuteReader();
            con.Dispose();
            con.Close();
        }
        public decimal genelToplamBul(int musteriId)
        {
            //SELECT SUM(dbo.Tbl_satislar.ADET* FIYAT) AS fiyat FROM dbo.Tbl_musteriler INNER JOIN dbo.Tbl_paketSiparis ON dbo.Tbl_musteriler.ID = dbo.Tbl_paketSiparis.MUSTERIID INNER JOIN Tbl_adisyonlar on Tbl_adisyonlar.ID = Tbl_paketSiparis.ADISYONID inner join dbo.Tbl_satislar ON dbo.Tbl_adisyonlar.ID = dbo.Tbl_satislar.ADİSYONID INNER JOIN dbo.Tbl_urunler ON dbo.Tbl_satislar.URUNID = dbo.Tbl_urunler.ID WHERE(dbo.Tbl_paketSiparis.MUSTERIID = @musteriId) AND(dbo.Tbl_paketSiparis.DURUM = 0)
            decimal geneltoplam = 0;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("select sum(TOPLAMTUTAR) from Tbl_hesapOdemeleri where MUSTERIID=@musteriId", con);
            cmd.Parameters.Add("musteriId", SqlDbType.Int).Value = musteriId;
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                geneltoplam = Convert.ToDecimal(cmd.ExecuteScalar());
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
            return geneltoplam;
        }

        public void adisyonpaketsiparisDetaylari(ListView lv, int adisyonId)
        {
            lv.Items.Clear();
            //decimal geneltoplam = 0;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("select Tbl_satislar.ID as satisID, Tbl_urunler.URUNAD,Tbl_urunler.FIYAT,Tbl_satislar.ADET from Tbl_satislar inner join Tbl_adisyonlar on Tbl_adisyonlar.ID=Tbl_satislar.ADISYONID inner join Tbl_urunler on Tbl_urunler.ID=Tbl_satislar.URUNID where Tbl_satislar.ADISYONID=@adisyonId", con);
            cmd.Parameters.Add("adisyonId", SqlDbType.Int).Value = adisyonId;
            SqlDataReader dr = null;
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                int i = 0;
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lv.Items.Add(dr["satisID"].ToString());
                    lv.Items[i].SubItems.Add(dr["URUNAD"].ToString());
                    lv.Items[i].SubItems.Add(dr["ADET"].ToString());
                    lv.Items[i].SubItems.Add(dr["FIYAT"].ToString());

                    i++;
                }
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
        }
    }
}
