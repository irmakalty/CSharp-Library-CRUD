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
    public partial class Form1 : Form
    {
        Kitap_CRUD _CRUD = new Kitap_CRUD();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


            List<Kitap> kitaps = _CRUD.GetKitapListe();
            grid_Liste.Rows.Clear();

            foreach (Kitap kitap in kitaps)
            {
                grid_Liste.Rows.Add();
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["KitapID"].Value = kitap.KitapId;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["KitapAdi"].Value = kitap.KitapAdi;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["Yazar"].Value = kitap.Yazar;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["KitapTuru"].Value = kitap.KitapTuru;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["SayfaSayisi"].Value = kitap.SayfaSayisi;


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetListe();
        }
        public void GetListe()

        {
            grid_Liste.Rows.Clear();// önce bütün satırları sil sonra tekrar yükle
            Kitap_CRUD cRUD = new Kitap_CRUD();

            List<Kitap> kitaps = cRUD.GetKitapListe();
            grid_Liste.Rows.Clear();

            foreach (Kitap kitap in kitaps)
            {
                grid_Liste.Rows.Add();
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["KitapID"].Value = kitap.KitapId;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["KitapAdi"].Value = kitap.KitapAdi;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["Yazar"].Value = kitap.Yazar;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["KitapTuru"].Value = kitap.KitapTuru;
                grid_Liste.Rows[grid_Liste.Rows.Count - 1].Cells["SayfaSayisi"].Value = kitap.SayfaSayisi;


            }
        }

        private void btnKitapEkle_Click(object sender, EventArgs e)
        {
            frm_KitapEkle frm = new frm_KitapEkle();
            frm.ShowDialog();
            GetListe();
        }

        private void grid_Liste_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != 5 && e.ColumnIndex != 6)// 5 tane sütun var 
                return;
            if (e.RowIndex == -1)
            {
                return;
            }
            int KitapID = Convert.ToInt32(grid_Liste.Rows[e.RowIndex].Cells["KitapID"].Value);

            label2.Text = KitapID.ToString();

            if (e.ColumnIndex == 5)
            {
                frm_KitapEkle frm = new frm_KitapEkle(KitapID);
                frm.ShowDialog();
                GetListe();
            }
            else
            {
                //veri silme
                _CRUD.KitapSil(KitapID);
                GetListe();
            }
          
        }
    } }
