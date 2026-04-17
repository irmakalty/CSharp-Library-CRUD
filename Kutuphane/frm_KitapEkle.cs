using Kutuphane.CRUD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kutuphane
{
    public partial class frm_KitapEkle : Form
    {
        Kitap_CRUD _CRUD = new Kitap_CRUD();
         private int KitapID = 0;
        public frm_KitapEkle()
        {
            InitializeComponent();
        }
        public frm_KitapEkle(int ID_)
        {
            
            this.KitapID= ID_;
            InitializeComponent();
        }

        private void KitapEkle_Load(object sender, EventArgs e)
        {
            if (KitapID > 0)// Güncelle
            {
               Kitap ktp = _CRUD.GetListe(KitapID);
                txtKitapAdi.Text = ktp.KitapAdi;
                txtYazar.Text = ktp.Yazar;
                txtTur.Text = ktp.KitapTuru;
                txtSayfaSayisi.Text=ktp.SayfaSayisi.ToString();

            }
            else
            {
                //yeni kayıt 
            }

        }


        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Kitap kitap = new Kitap();

            kitap.KitapAdi = txtKitapAdi.Text;
            kitap.Yazar = txtYazar.Text;
            kitap.KitapTuru = txtTur.Text;
            int girilenSayfa = 0;
            int.TryParse(txtSayfaSayisi.Text, out girilenSayfa);
            kitap.SayfaSayisi = girilenSayfa;

            kitap.KitapId = KitapID;
            
            

            if (KitapID == 0)
                _CRUD.KitapEkle(kitap);

            else 
            { 
            _CRUD.KitapGüncelle(kitap);
            }
               

            //kitap.SayfaSayisi=Convert.ToInt32(txtSayfaSayisi.Text);


           
            //_CRUD.KitapEkle(kitap);
            this.Close();
        }

       
    }
}
