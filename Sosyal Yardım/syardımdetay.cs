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
    public partial class syardımdetay : DevExpress.XtraEditors.XtraForm
    {
        public string baglanticümlecigi,kartid;
        public syardımdetay(string baglanticümlem, string kartidim)
        {
            InitializeComponent();
            baglanticümlecigi = baglanticümlem;
            kartid = kartidim;
        }
        public OleDbConnection baglanti = new OleDbConnection();
        public void yardımtip()
        {
            baglanti.Open();
            string sorgu = "SELECT * FROM syardımtip ORDER BY id DESC";
            OleDbCommand cmd = new OleDbCommand(sorgu, baglanti);
            OleDbDataReader oku = null;
            oku = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("id",typeof(string));
            dt.Columns.Add("yardımtipi", typeof(string));
            dt.Load(oku);
            yardımadı.Properties.ValueMember = "id";
            yardımadı.Properties.DisplayMember = "yardımtipi";
            yardımadı.Properties.DataSource = dt;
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
            syardımtip ac = new syardımtip(baglanticümlecigi);
            ac.ShowDialog();
        }
        public void kaydetveri()
        {
            if (Yıl.Text == "" || yardımadı.Text == "")
            {
                XtraMessageBox.Show("Yıldız İle Gösterilen Alanlar \n Boş Geçilemez Lütfen Doldurunuz", "Uyarı...");
            }
            else
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("INSERT INTO syardımdetay (kartid,yardımtipid,yıl,tarih,ücret,aciklama) values (@kartid,@yardımtipid,@yıl,@tarih,@ücret,@aciklama)", baglanti);
                cmd.Parameters.Add("kartid", OleDbType.VarChar).Value = kartid;
                cmd.Parameters.Add("yardımtipid", OleDbType.VarChar).Value = yardımadı.EditValue;
                cmd.Parameters.Add("yıl", OleDbType.VarChar).Value = Yıl.Text;
                cmd.Parameters.Add("tarih", OleDbType.VarChar).Value = dateEdit1.Text;
                cmd.Parameters.Add("ücret", OleDbType.VarChar).Value = textEdit6.Text;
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
            string sorgu = "SELECT syardımdetay.id,syardımdetay.yıl,syardımtip.yardımtipi,syardımdetay.tarih,syardımdetay.ücret,syardımdetay.aciklama FROM syardımdetay LEFT JOIN syardımtip ON syardımdetay.yardımtipid=syardımtip.id WHERE kartid LIKE '" + kartid + "' ORDER BY syardımdetay.id DESC";
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand(sorgu, baglanti);
            OleDbDataReader oku = null;
            oku = cmd.ExecuteReader();
            DataTable dt = new DataTable();           
            dt.Columns.Add("Yıl", Type.GetType("System.String"));
            dt.Columns.Add("Yardım Adı", Type.GetType("System.String"));
            dt.Columns.Add("Tarih", Type.GetType("System.String"));
            dt.Columns.Add("Ücret", Type.GetType("System.String"));
            dt.Columns.Add("Açıklama", Type.GetType("System.String"));
            dt.Columns.Add("id", Type.GetType("System.String"));
            while (oku.Read())
            {
                DataRow dr = dt.NewRow();
                dr[0] = oku["yıl"].ToString();
                dr[1] = oku["yardımtipi"].ToString();
                dr[2] = oku["tarih"].ToString();
                dr[3] = oku["ücret"].ToString();
                dr[4] = oku["aciklama"].ToString();
                dr[5] = oku["id"].ToString();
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
            Yıl.Text = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "Yıl"));
            yardımadı.Text = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "Yardım Adı"));
            dateEdit1.Text = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "Tarih"));
            textEdit6.Text = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "Ücret"));
            memoEdit1.Text = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "Açıklama"));
            kaydet.Enabled=false;
            güncelle.Enabled = true;
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("DELETE FROM syardımdetay WHERE id like '" + Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "id")) + "' ", baglanti);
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
                if (Yıl.Text == "" || yardımadı.Text == "")
                {
                    XtraMessageBox.Show("Yıldız İle Gösterilen Alanlar \n Boş Geçilemez Lütfen Doldurunuz", "Uyarı...");
                }
                else
                {
                    baglanti.Open();
                    OleDbCommand cmd = new OleDbCommand("UPDATE syardımdetay SET yardımtipid=@yardımtipid,yıl=@yıl,tarih=@tarih,ücret=@ücret,aciklama=@aciklama WHERE id like '" + güncellemeid + "' ", baglanti);
                    cmd.Parameters.AddWithValue("yardımtipid", yardımadı.EditValue);
                    cmd.Parameters.AddWithValue("yıl", Yıl.Text);
                    cmd.Parameters.AddWithValue("tarih", dateEdit1.Text);
                    cmd.Parameters.AddWithValue("ücret", textEdit6.Text);
                    cmd.Parameters.AddWithValue("aciklama", memoEdit1.Text);
                    if (cmd.ExecuteNonQuery() == 1)
                    {
                        XtraMessageBox.Show("Kayıt Güncellendi...", "Bilgi...");
                        Yıl.Text = "";
                        textEdit6.Text = "";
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