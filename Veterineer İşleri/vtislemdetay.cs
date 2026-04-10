using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.OleDb;

namespace Belediyem
{
    public partial class vtislemdetay : DevExpress.XtraEditors.XtraForm
    {
        public string baglanticümlecigi,kartid;
        public vtislemdetay(string baglanticümlem, string kartidim)
        {
            InitializeComponent();
            baglanticümlecigi = baglanticümlem;
            kartid = kartidim;
        }
        public OleDbConnection baglanti = new OleDbConnection();
        public void yardımtip()
        {
            baglanti.Open();
            string sorgu = "SELECT * FROM vtislemtip ORDER BY id DESC";
            OleDbCommand cmd = new OleDbCommand(sorgu, baglanti);
            OleDbDataReader oku = null;
            oku = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("id",typeof(string));
            dt.Columns.Add("islemadi", typeof(string));
            dt.Load(oku);
            islemadi.Properties.ValueMember = "id";
            islemadi.Properties.DisplayMember = "islemadi";
            islemadi.Properties.DataSource = dt;
            oku.Close();
            baglanti.Close();

        }
        private void syardımdetay_Load(object sender, EventArgs e)
        {
            baglanti.ConnectionString = baglanticümlecigi.ToString();
            güncelle.Enabled = false;
            kaydet.Enabled = true;
            yardımtip();
            listele();
        }

        private void vazgeç_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            vthvnislemtip ac = new vthvnislemtip(baglanticümlecigi);
            ac.ShowDialog();
        }
        public void kaydetveri()
        {
            if (dateEdit1.Text == "" || islemadi.Text == "")
            {
                XtraMessageBox.Show("Yıldız İle Gösterilen Alanlar \n Boş Geçilemez Lütfen Doldurunuz", "Uyarı...");
            }
            else
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("INSERT INTO vthayvandetay (hayvanid,islemtar,islemtip,aciklama) values (@hayvanid,@islemtar,@islemtip,@aciklama)", baglanti);
                cmd.Parameters.Add("hayvanid", OleDbType.VarChar).Value = kartid;
                cmd.Parameters.Add("islemtar", OleDbType.VarChar).Value = dateEdit1.Text;
                cmd.Parameters.Add("islemtip", OleDbType.VarChar).Value = islemadi.EditValue;
                cmd.Parameters.Add("aciklama", OleDbType.VarChar).Value = memoEdit1.Text;               
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Kayıt Başarılı...", "Bilgi...");
                    baglanti.Close();
                }
                else
                {
                    XtraMessageBox.Show("Kayıt Başarısız...", "Hata...");
                }
                baglanti.Close();
            }
        }
        public void listele()
        {
            baglanti.Close();
            string sorgu = "SELECT vtislemtip.islemadi, vthayvandetay.islemtar, vthayvandetay.aciklama, vthayvandetay.id, vthayvandetay.hayvanid FROM vtislemtip INNER JOIN vthayvandetay" +
                " ON vtislemtip.id = vthayvandetay.islemtip WHERE hayvanid LIKE '" + kartid + "' ORDER BY vthayvandetay.id DESC";
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand(sorgu, baglanti);
            OleDbDataReader oku = null;
            oku = cmd.ExecuteReader();
            DataTable dt = new DataTable();           
            dt.Columns.Add("İşlem Adı", Type.GetType("System.String"));
            dt.Columns.Add("İşlem Tarihi", Type.GetType("System.String"));
            dt.Columns.Add("Açıklama", Type.GetType("System.String"));            
            dt.Columns.Add("id", Type.GetType("System.String"));
            while (oku.Read())
            {
                DataRow dr = dt.NewRow();
                dr[0] = oku["islemadi"].ToString();
                dr[1] = oku["islemtar"].ToString();
                dr[2] = oku["aciklama"].ToString();
                dr[3] = oku["id"].ToString();            
                dt.Rows.Add(dr);
            }
            gridControl1.DataSource = dt;
            oku.Close();
            baglanti.Close();
            gridView1.Columns["id"].Visible = false;  
        }
        private void kaydet_Click(object sender, EventArgs e)
        {
            kaydetveri();
            listele();
        }
        string güncellemeid;
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {            
            güncellemeid = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "id"));
            islemadi.Text = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "İşlem Adı"));
            dateEdit1.Text = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "İşlem Tarihi"));
            memoEdit1.Text = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "Açıklama"));          
            kaydet.Enabled=false;
            güncelle.Enabled = true;
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("DELETE FROM vthayvandetay WHERE id like '" + Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "id")) + "' ", baglanti);
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Kayıt Silindi...", "Bilgi...");

                }
                else
                {
                    XtraMessageBox.Show("Kayıt Silinemedi...", "Hata...");
                }
                baglanti.Close();
            }
            catch
            {
                baglanti.Close();
            }
            listele();
        }

        private void gridControl1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && gridView1.SelectedRowsCount == 1)
            {
                menü.ShowPopup(MousePosition);
            }
        }

        private void güncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dateEdit1.Text == "" || islemadi.Text == "")
                {
                    XtraMessageBox.Show("Yıldız İle Gösterilen Alanlar \n Boş Geçilemez Lütfen Doldurunuz", "Uyarı...");
                }
                else
                {
                    baglanti.Open();
                    OleDbCommand cmd = new OleDbCommand("UPDATE vthayvandetay SET islemtip=@islemtip,islemtar=@islemtar,aciklama=@aciklama WHERE id like '" + güncellemeid + "' ", baglanti);
                    cmd.Parameters.AddWithValue("islemtip", islemadi.EditValue);
                    cmd.Parameters.AddWithValue("islemtar", dateEdit1.Text);
                    cmd.Parameters.AddWithValue("aciklama", memoEdit1.Text);                    
                    if (cmd.ExecuteNonQuery() == 1)
                    {
                        XtraMessageBox.Show("Kayıt Güncellendi...", "Bilgi...");
                        memoEdit1.Text = "";                      
                        güncelle.Enabled = false;
                        kaydet.Enabled = true;

                    }
                    else
                    {
                        XtraMessageBox.Show("Kayıt Güncellenemedi...", "Hata...");
                    }
                    baglanti.Close();
                    listele();
                }
            }
            catch
            {
                baglanti.Close();
            }
        }
    }
}