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
using System.IO;

namespace Belediyem
{
    public partial class Anaform : DevExpress.XtraEditors.XtraForm
    {
        public string baglanticümlecigi, kullaniciid;
        public Anaform(string baglanticümlem,string kulidim)
        {
            InitializeComponent();
            baglanticümlecigi = baglanticümlem;
            kullaniciid = kulidim;
        }
        public OleDbConnection baglanti = new OleDbConnection();
        public string yedekdurum, dizin;
        private void Anaform_FormClosing(object sender, FormClosingEventArgs e)
        {            
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand("SELECT * FROM sirket  ", baglanti);
            OleDbDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
               yedekdurum = oku["yedek"].ToString();
               dizin = oku["dizin"].ToString();
            }
            oku.Close();
            baglanti.Close();
            if (yedekdurum == "Alınsın")
            {
                Dispose();
                try
                {
                    string dosyayolu = Application.StartupPath + "\\Data.mdb";
                    string dosyaadı = DateTime.Now.ToString("dd.MM.yyyy");                  
                    File.Copy(dosyayolu, dizin + @"/" + dosyaadı + " " + "backup.mdb", true);
                    XtraMessageBox.Show(dizin + "\n" + "Adresine Veri Tabanı Yedeği Alınmıştır", "Bilgi......", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                catch
                {
                }

            }
            Application.Exit();
        }
        public void kulbilgileri()
        {
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand("SELECT * FROM kullanıcılar WHERE id like '"+kullaniciid+"' ",baglanti);
            OleDbDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                tema.LookAndFeel.SkinName=oku["tema"].ToString();
                this.Text = "Belediyem(" + oku["adı"].ToString() + " " + oku["soyadı"].ToString() + ")";
            }
            oku.Close();
            baglanti.Close();
        }
        private void Anaform_Load(object sender, EventArgs e)
        {
            baglanti.ConnectionString = baglanticümlecigi.ToString();
            kulbilgileri();
            temagüncelle.Start();
            syardımaktifliste();
            hayvanaktifliste();
        }

        private void temagüncelle_Tick(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE kullanıcılar SET tema=@tema WHERE id like'" + kullaniciid + "'", baglanti);
                cmd.Parameters.AddWithValue("tema", tema.LookAndFeel.SkinName);
                cmd.ExecuteNonQuery();
                baglanti.Close();
            }
            catch
            {
                baglanti.Close();
            }
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            kullanıcıprofili ac = new kullanıcıprofili(baglanticümlecigi,kullaniciid);
            ac.ShowDialog();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            kullanıcıkayıt ac = new kullanıcıkayıt(baglanticümlecigi,kullaniciid);
            ac.ShowDialog();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                string dosyayolu = Application.StartupPath + "\\Data.mdb";
                string dosyaadı = DateTime.Now.ToString("dd.MM.yyyy");
                FolderBrowserDialog fdb = new FolderBrowserDialog();
                if (fdb.ShowDialog() == DialogResult.OK)
                {
                    string backuppath = fdb.SelectedPath.ToString();
                    File.Copy(dosyayolu, backuppath + @"/" + dosyaadı + " " + "backup.mdb", true);
                    XtraMessageBox.Show("Veri Tabanı Yedeği Alınmıştır", "Bilgi");
                }
                else
                {
                    XtraMessageBox.Show("Veri Tabanı Yedeği Alma İşlemi İptal Edildi", "Bilgi");
                }
            }
            catch
            {
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ayarlar ac = new ayarlar(baglanticümlecigi,kullaniciid);
            ac.ShowDialog();
        }

        private void navButton2_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            syyenikayıt ac = new syyenikayıt(baglanticümlecigi,null,"0");
            ac.ShowDialog();
        }
        public void syardımaktifliste()
        {
            string sorgu = "SELECT * FROM syardımkartı WHERE aktif like '1' ORDER BY id DESC";
            baglanti.Open();
            OleDbCommand cmd =new OleDbCommand(sorgu,baglanti);
            OleDbDataReader oku = null;
            oku = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("Tc Kimlik",Type.GetType("System.String"));
            dt.Columns.Add("Adı", Type.GetType("System.String"));
            dt.Columns.Add("Soyadı", Type.GetType("System.String"));
            dt.Columns.Add("Telefon", Type.GetType("System.String"));
            dt.Columns.Add("Uyruk", Type.GetType("System.String"));
            dt.Columns.Add("Adres", Type.GetType("System.String"));
            dt.Columns.Add("Medeni Durumu", Type.GetType("System.String"));
            dt.Columns.Add("Cinsiyet", Type.GetType("System.String"));
            dt.Columns.Add("Aktiflik", Type.GetType("System.String"));
            dt.Columns.Add("id", Type.GetType("System.String"));
            while (oku.Read())
            {
                DataRow dr = dt.NewRow();
                dr[0] = oku["tc"].ToString();
                dr[1] = oku["adı"].ToString();
                dr[2] = oku["soyadı"].ToString();
                dr[3] = oku["tel"].ToString();
                if (oku["uyruk"].ToString() == "0")
                {
                    dr[4] = "Tc";
                }
                else if (oku["uyruk"].ToString() == "1")
                {
                    dr[4] = "Diğer";
                }
                dr[5] = oku["adres"].ToString();
                if (oku["medenidurum"].ToString() == "0")
                {
                    dr[6] = "Evli";
                }
                else if (oku["medenidurum"].ToString() == "1")
                {
                    dr[6] = "Bekar";
                }
                else if (oku["medenidurum"].ToString() == "2")
                {
                    dr[6] = "Dul";
                }
                if (oku["cinsiyet"].ToString() == "0")
                {
                    dr[7] ="Erkek";
                }
                else if (oku["cinsiyet"].ToString() == "1")
                {
                    dr[7] = "Kadın";
                }

                dr[8] = oku["aktif"].ToString();
                dr[9] = oku["id"].ToString();
                dt.Rows.Add(dr);
            }
            gridControl1.DataSource = dt;
            oku.Close();
            baglanti.Close();
            gridView1.Columns["id"].Visible = false;
            gridView1.Columns["Aktiflik"].Visible = false;

        }
        public void syardımpasifliste()
        {
            string sorgu = "SELECT * FROM syardımkartı WHERE aktif like '0' ORDER BY id DESC";
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand(sorgu, baglanti);
            OleDbDataReader oku = null;
            oku = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("Tc Kimlik", Type.GetType("System.String"));
            dt.Columns.Add("Adı", Type.GetType("System.String"));
            dt.Columns.Add("Soyadı", Type.GetType("System.String"));
            dt.Columns.Add("Telefon", Type.GetType("System.String"));
            dt.Columns.Add("Uyruk", Type.GetType("System.String"));
            dt.Columns.Add("Adres", Type.GetType("System.String"));
            dt.Columns.Add("Medeni Durumu", Type.GetType("System.String"));
            dt.Columns.Add("Cinsiyet", Type.GetType("System.String"));
            dt.Columns.Add("Aktiflik", Type.GetType("System.String"));
            dt.Columns.Add("id", Type.GetType("System.String"));
            while (oku.Read())
            {
                DataRow dr = dt.NewRow();
                dr[0] = oku["tc"].ToString();
                dr[1] = oku["adı"].ToString();
                dr[2] = oku["soyadı"].ToString();
                dr[3] = oku["tel"].ToString();
                if (oku["uyruk"].ToString() == "0")
                {
                    dr[4] = "Tc";
                }
                else if (oku["uyruk"].ToString() == "1")
                {
                    dr[4] = "Diğer";
                }
                dr[5] = oku["adres"].ToString();
                if (oku["medenidurum"].ToString() == "0")
                {
                    dr[6] = "Evli";
                }
                else if (oku["medenidurum"].ToString() == "1")
                {
                    dr[6] = "Bekar";
                }
                else if (oku["medenidurum"].ToString() == "2")
                {
                    dr[6] = "Dul";
                }
                if (oku["cinsiyet"].ToString() == "0")
                {
                    dr[7] = "Erkek";
                }
                else if (oku["cinsiyet"].ToString() == "1")
                {
                    dr[7] = "Kadın";
                }
                dr[8] = oku["aktif"].ToString();
                dr[9] = oku["id"].ToString();
                dt.Rows.Add(dr);
            }
            gridControl1.DataSource = dt;
            oku.Close();
            baglanti.Close();
            gridView1.Columns["id"].Visible = false;
            gridView1.Columns["Aktiflik"].Visible = false;

        }
        private void navButton3_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            syardımaktifliste();

        }

        private void navButton4_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            syardımpasifliste();
        }

        private void gridControl1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && gridView1.SelectedRowsCount == 1)
            {
                if (Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "Aktiflik")) == "0")
                {
                    barButtonItem9.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    barButtonItem8.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                }
                else
                {
                    barButtonItem9.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    barButtonItem8.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                }
                sosyalmenü.ShowPopup(MousePosition);
            }
        }

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE syardımkartı SET aktif=@aktif WHERE id like '" + Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "id")) + "' ", baglanti);
                cmd.Parameters.AddWithValue("aktif", "1");                
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Kart Açıldı...", "Bilgi...");
                   
                }
                else
                {
                    XtraMessageBox.Show("Kart Açılamadı...", "Hata...");
                }
                baglanti.Close();
            }
            catch
            {
                baglanti.Close();
            }
            syardımpasifliste();
        }

        private void barButtonItem9_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE syardımkartı SET aktif=@aktif WHERE id like '" + Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "id")) + "' ", baglanti);
                cmd.Parameters.AddWithValue("aktif", "0");
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Kart Kapatıldı...", "Bilgi...");
                  
                }
                else
                {
                    XtraMessageBox.Show("Kart Kapatılamadı...", "Hata...");
                }
                baglanti.Close();
            }
            catch
            {
                baglanti.Close();
            }
            syardımaktifliste();
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            syyenikayıt ac = new syyenikayıt(baglanticümlecigi, Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "id")), "1");
            ac.ShowDialog();
        }

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            syardımdetay ac = new syardımdetay(baglanticümlecigi, Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "id")));
            ac.ShowDialog();

        }

        private void navButton5_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            Rptform ac = new Rptform("1",null);
            ac.ShowDialog();
        }

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Rptform ac = new Rptform("2", Convert.ToString(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "id")));
            ac.ShowDialog();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            profilguncelleme ac = new profilguncelleme(baglanticümlecigi, kullaniciid);
            ac.ShowDialog();
        }

        private void navButton1_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            vtyenikayıt ac = new vtyenikayıt(baglanticümlecigi,kullaniciid,"0");
            ac.ShowDialog();
        }
        public void hayvanaktifliste()
        {
            string sorgu = "SELECT vthayvankartı.küpeno, vthayvancinsi.hayvancinsi, vthayvankartı.cinsiyet,  "+
                        "vthayvankartı.sahiplikdurum, vthayvankartı.sahipadsoyad, vthayvankartı.sahiptel,  "+
                        "vthayvankartı.sahiptar, vthayvankartı.sahipadres, vthayvankartı.aktif, vthayvankartı.id  "+
                        "FROM vthayvancinsi right JOIN vthayvankartı ON vthayvancinsi.id = vthayvankartı.cinsi  "+
                        "WHERE aktif like '1' ORDER BY vthayvankartı.id DESC";
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand(sorgu, baglanti);
            OleDbDataReader oku = null;
            oku = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("Küpe Numarası", Type.GetType("System.String"));
            dt.Columns.Add("Cinsi", Type.GetType("System.String"));
            dt.Columns.Add("Cinsiyet", Type.GetType("System.String"));
            dt.Columns.Add("Sahiplik Durumu", Type.GetType("System.String"));
            dt.Columns.Add("Sahibinin Adı Soyadı", Type.GetType("System.String"));
            dt.Columns.Add("Sahiplenme Telefon", Type.GetType("System.String"));
            dt.Columns.Add("Sahiplenme Tarihi", Type.GetType("System.String")); 
            dt.Columns.Add("Sahip Adres", Type.GetType("System.String"));           
            dt.Columns.Add("Aktiflik", Type.GetType("System.String"));
            dt.Columns.Add("id", Type.GetType("System.String"));
            while (oku.Read())
            {
                DataRow dr = dt.NewRow();
                dr[0] = oku["küpeno"].ToString();
                dr[1] = oku["hayvancinsi"].ToString();
                if (oku["cinsiyet"].ToString() == "0")
                {
                    dr[2] = "Erkek";
                }
                else if (oku["cinsiyet"].ToString() == "1")
                {
                    dr[2] = "Dişi";
                }
                if (oku["sahiplikdurum"].ToString() == "0")
                {
                    dr[3] = "Sokak Hayvanı";
                }
                else if (oku["sahiplikdurum"].ToString() == "1")
                {
                    dr[3] = "Sahipli";
                }
                dr[4] = oku["sahipadsoyad"].ToString();
                dr[5] = oku["sahiptel"].ToString();
                dr[6] = oku["sahiptar"].ToString();
                dr[7] = oku["sahipadres"].ToString();               
                dr[8] = oku["aktif"].ToString();
                dr[9] = oku["id"].ToString();
                dt.Rows.Add(dr);
            }
            gridControl2.DataSource = dt;
            oku.Close();
            baglanti.Close();
            gridView2.Columns["id"].Visible = false;
            gridView2.Columns["Aktiflik"].Visible = false;

        }
        private void navButton6_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            hayvanaktifliste();
        }
        public void hayvanpasifliste()
        {
            string sorgu = "SELECT vthayvankartı.küpeno, vthayvancinsi.hayvancinsi, vthayvankartı.cinsiyet,  " +
                        "vthayvankartı.sahiplikdurum, vthayvankartı.sahipadsoyad, vthayvankartı.sahiptel,  " +
                        "vthayvankartı.sahiptar, vthayvankartı.sahipadres, vthayvankartı.aktif, vthayvankartı.id  " +
                        "FROM vthayvancinsi right JOIN vthayvankartı ON vthayvancinsi.id = vthayvankartı.cinsi  " +
                        "WHERE aktif like '0' ORDER BY vthayvankartı.id DESC";
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand(sorgu, baglanti);
            OleDbDataReader oku = null;
            oku = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("Küpe Numarası", Type.GetType("System.String"));
            dt.Columns.Add("Cinsi", Type.GetType("System.String"));
            dt.Columns.Add("Cinsiyet", Type.GetType("System.String"));
            dt.Columns.Add("Sahiplik Durumu", Type.GetType("System.String"));
            dt.Columns.Add("Sahibinin Adı Soyadı", Type.GetType("System.String"));
            dt.Columns.Add("Sahiplenme Telefon", Type.GetType("System.String"));
            dt.Columns.Add("Sahiplenme Tarihi", Type.GetType("System.String"));
            dt.Columns.Add("Sahip Adres", Type.GetType("System.String"));
            dt.Columns.Add("Aktiflik", Type.GetType("System.String"));
            dt.Columns.Add("id", Type.GetType("System.String"));
            while (oku.Read())
            {
                DataRow dr = dt.NewRow();
                dr[0] = oku["küpeno"].ToString();
                dr[1] = oku["hayvancinsi"].ToString();
                if (oku["cinsiyet"].ToString() == "0")
                {
                    dr[2] = "Erkek";
                }
                else if (oku["cinsiyet"].ToString() == "1")
                {
                    dr[2] = "Dişi";
                }
                if (oku["sahiplikdurum"].ToString() == "0")
                {
                    dr[3] = "Sokak Hayvanı";
                }
                else if (oku["sahiplikdurum"].ToString() == "1")
                {
                    dr[3] = "Sahipli";
                }
                dr[4] = oku["sahipadsoyad"].ToString();
                dr[5] = oku["sahiptel"].ToString();
                dr[6] = oku["sahiptar"].ToString();
                dr[7] = oku["sahipadres"].ToString();
                dr[8] = oku["aktif"].ToString();
                dr[9] = oku["id"].ToString();
                dt.Rows.Add(dr);
            }
            gridControl2.DataSource = dt;
            oku.Close();
            baglanti.Close();
            gridView2.Columns["id"].Visible = false;
            gridView2.Columns["Aktiflik"].Visible = false;

        }
        private void navButton7_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            hayvanpasifliste();
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            vtyenikayıt ac = new vtyenikayıt(baglanticümlecigi, Convert.ToString(gridView2.GetRowCellValue(gridView2.FocusedRowHandle, "id")), "1");
            ac.ShowDialog();
        }

        private void gridControl2_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && gridView2.SelectedRowsCount == 1)
            {
                if (Convert.ToString(gridView2.GetRowCellValue(gridView2.FocusedRowHandle, "Aktiflik")) == "0")
                {
                    barButtonItem15.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    barButtonItem14.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                }
                else
                {
                    barButtonItem15.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    barButtonItem14.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                }
                veterinermenü.ShowPopup(MousePosition);
            }
        }

        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            vtislemdetay ac = new vtislemdetay(baglanticümlecigi, Convert.ToString(gridView2.GetRowCellValue(gridView2.FocusedRowHandle, "id")));
            ac.ShowDialog();
        }

        private void barButtonItem13_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Rptform ac = new Rptform("4", Convert.ToString(gridView2.GetRowCellValue(gridView2.FocusedRowHandle, "id")));
            ac.ShowDialog();
        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE vthayvankartı SET aktif=@aktif WHERE id like '" + Convert.ToString(gridView2.GetRowCellValue(gridView2.FocusedRowHandle, "id")) + "' ", baglanti);
                cmd.Parameters.AddWithValue("aktif", "1");
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Kart Açıldı...", "Bilgi...");

                }
                else
                {
                    XtraMessageBox.Show("Kart Açılamadı...", "Hata...");
                }
                baglanti.Close();
            }
            catch
            {
                baglanti.Close();
            }
            hayvanpasifliste();
        }

        private void barButtonItem15_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE vthayvankartı SET aktif=@aktif WHERE id like '" + Convert.ToString(gridView2.GetRowCellValue(gridView2.FocusedRowHandle, "id")) + "' ", baglanti);
                cmd.Parameters.AddWithValue("aktif", "0");
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Kart Kapatıldı...", "Bilgi...");

                }
                else
                {
                    XtraMessageBox.Show("Kart Kapatılamadı...", "Hata...");
                }
                baglanti.Close();
            }
            catch
            {
                baglanti.Close();
            }
            hayvanaktifliste();
        }

        private void navButton8_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            Rptform ac = new Rptform("3", null);
            ac.ShowDialog();
        }

        
    }
}