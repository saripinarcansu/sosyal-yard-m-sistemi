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
    public partial class vthayvanislemtip : DevExpress.XtraEditors.XtraForm
    {
        public string baglanticümlecigi;
        public vthayvanislemtip(string baglanticümlem)
        {
            InitializeComponent();
            baglanticümlecigi = baglanticümlem;
        }
        public OleDbConnection baglanti = new OleDbConnection();
        public void kaydet()
        {
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand("INSERT INTO vthayvancinsi (hayvancinsi) values (@hayvancinsi)", baglanti);
            cmd.Parameters.Add("hayvancinsi", OleDbType.VarChar).Value = textEdit2.Text;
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
        public void güncelle()
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE vthayvancinsi SET hayvancinsi=@hayvancinsi WHERE id like '" + güncellemeid + "' ", baglanti);
                cmd.Parameters.AddWithValue("hayvancinsi", textEdit2.Text);
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Kayıt Güncellendi...", "Bilgi...");

                }
                else
                {
                    XtraMessageBox.Show("Kayıt Güncellenemedi...", "Hata...");
                }
                baglanti.Close();
            }
            catch
            {
                baglanti.Close();
            }
        }
        public void listele()
        {
            baglanti.Close();
            string sorgu = "SELECT * FROM vthayvancinsi ORDER BY id DESC";
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand(sorgu, baglanti);
            OleDbDataReader oku = null;
            oku = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("Hayvan Cinsi", Type.GetType("System.String"));            
            dt.Columns.Add("id", Type.GetType("System.String"));
            while (oku.Read())
            {
                DataRow dr = dt.NewRow();
                dr[0] = oku["hayvancinsi"].ToString();                
                dr[1] = oku["id"].ToString();
                dt.Rows.Add(dr);
            }
            gridControl1.DataSource = dt;
            oku.Close();
            baglanti.Close();
            gridView1.Columns["id"].Visible = false;           
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (simpleButton1.Text == "Kaydet")
            {
                kaydet();
                listele();
                textEdit2.Text = "";
            }
            else
            {
                güncelle();
                listele();
                simpleButton1.Text = "Kaydet";
                textEdit2.Text = "";
            }
        }

        private void syardımtip_Load(object sender, EventArgs e)
        {
            baglanti.ConnectionString = baglanticümlecigi.ToString();
            listele();
        }

        private void gridControl1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && gridView1.SelectedRowsCount == 1)
            {               
                menü.ShowPopup(MousePosition);
            }
        }
        string güncellemeid;
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            güncellemeid = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "id"));
            textEdit2.Text = Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "Hayvan Cinsi"));
            simpleButton1.Text = "Güncelle";
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("DELETE FROM vthayvancinsi WHERE id like '" + Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "id")) + "' ", baglanti);                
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
    }
}