using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Kutuphane.CRUD
{
    public class Kitap_CRUD
    {
        //Kitapları Listele
        public List<Kitap> GetKitapListe()
        {
            List<Kitap>kitaps = new List<Kitap>();
            
            using(SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT*FROM Kutuphane", con);
                con.Open();
                SqlDataReader dr=cmd.ExecuteReader();

                while (dr.Read())
                {
                    kitaps.Add(
                    new Kitap
                    {
                        KitapId=Convert.ToInt32(dr["KitapID"]),
                        KitapAdi = dr["KitapAdi"].ToString(),
                        Yazar = dr["Yazar"].ToString(),
                        KitapTuru= dr["KitapTuru"].ToString(),
                        SayfaSayisi= Convert.ToInt32(dr["SayfaSayisi"])

                    }
                        );
                }
            }

            return kitaps;
        }

        // Tek Kitap Listeleme
        public Kitap GetListe(int KitapID)
        {
             Kitap kitap= new Kitap();

            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT*FROM Kutuphane WHERE KitapID=@KitapID", con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    kitap.KitapId = Convert.ToInt32(dr["KitapID"]);
                    kitap.KitapAdi = dr["KitapAdi"].ToString();
                    kitap.Yazar = dr["Yazar"].ToString();
                    kitap.KitapTuru = dr["KitapTuru"].ToString();
                    kitap.SayfaSayisi = Convert.ToInt32(dr["SayfaSayisi"]);
                }
            }

            return kitap;
        }

        // kitap ekle
        public void KitapEkle(Kitap kitap)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Kutuphane(KitapAdi,Yazar,KitapTuru,SayfaSayisi) VALUES(@kitapadi,@yazar,@kitapturu,@sayfasayisi)", con);
                cmd.Parameters.AddWithValue("@kitapadi", kitap.KitapAdi);
                cmd.Parameters.AddWithValue("@yazar", kitap.Yazar);
                cmd.Parameters.AddWithValue("@kitapturu", kitap.KitapTuru);
                cmd.Parameters.AddWithValue("@sayfasayisi", kitap.SayfaSayisi);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //kitap güncelle
        public void KitapGüncelle(Kitap kitap)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Kutuphane SET  KitapAdi=@kitapadi, Yazar=@yazar, KitapTuru=@kitapturu, SayfaSayisi=@sayfasayisi WHERE KitapID=@KitapID", con);
                cmd.Parameters.AddWithValue("@kitapadi", kitap.KitapAdi);
                cmd.Parameters.AddWithValue("@yazar", kitap.Yazar);
                cmd.Parameters.AddWithValue("@kitapturu", kitap.KitapTuru);
                cmd.Parameters.AddWithValue("@sayfasayisi", kitap.SayfaSayisi);
                cmd.Parameters.AddWithValue("KitapID", kitap.KitapId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //kitap sil
        public void KitapSil(int KitapID)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE Kutuphane WHERE KitapID=@KitapId", con);
         
                cmd.Parameters.AddWithValue("@KitapId",KitapID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
