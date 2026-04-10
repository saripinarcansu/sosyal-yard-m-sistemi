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
    public partial class profilguncelleme : DevExpress.XtraEditors.XtraForm
    {
        string baglanticümlecigi, kulid;
        public profilguncelleme(string baglanticümlecigim, string kulidimiz)
        {
            InitializeComponent();
            kulid = kulidimiz;
            baglanticümlecigi = baglanticümlecigim;
        }
        OleDbConnection baglanti = new OleDbConnection();
        private void profilguncelleme_Load(object sender, EventArgs e)
        {
            baglanti.ConnectionString = baglanticümlecigi.ToString();
            vericek();         


        }
        string resimyolumuz, resimadimiz;
        public void vericek()
        {
            try
            {
                string sorgu = "SELECT * FROM kullanıcılar WHERE id like'" + kulid.ToString() + "'";
                baglanti.Open();
                OleDbCommand veri = new OleDbCommand(sorgu, baglanti);
                OleDbDataReader oku = veri.ExecuteReader();
                while (oku.Read())
                {
                    textEdit6.Text = oku["kuladi"].ToString();
                    textEdit1.Text = oku["adı"].ToString();
                    textEdit2.Text = oku["soyadı"].ToString();
                    textEdit3.Text = oku["meslegi"].ToString();
                    textEdit4.Text = oku["tel"].ToString();
                    memoEdit1.Text = oku["adres"].ToString();
                    pictureEdit1.Image = GetCopyImage(Application.StartupPath + "\\profil\\" + oku["resim"].ToString() + "");
                    resimyolumuz = Application.StartupPath + "\\profil\\" + oku["resim"].ToString() + "";
                    resimadimiz = oku["resim"].ToString();                    
                }
                oku.Close();
                baglanti.Close();

            }
            catch
            {
                baglanti.Close();

            }
        }
        public Image GetCopyImage(string path)
        {
            using (Image im = Image.FromFile(path))
            {
                Bitmap bm = new Bitmap(im);
                return bm;
            }
        }
        OpenFileDialog dialog =new OpenFileDialog();
        string profilresim;
        public void guncelle()
        {
            DateTime dt= DateTime.Now;
            DateTime dateString = DateTime.Now;
            string saat = dateString.Hour.ToString();
            string dakika = dateString.Minute.ToString();
            string saniye = dateString.Second.ToString();
            string sn = saat + "." + dakika + "." + saniye + ".";
            string tarih = dt.ToString("dd.MM.yyyy");

            if (textEdit6.Text == "" || textEdit1.Text == "" || textEdit2.Text == "")
            {
                XtraMessageBox.Show("Yıldız ile gösterilen alanlar boş geçilemez \n  Lütfen yıldızlı alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            }
            else
            {
                try
                {
                    if (dialog.SafeFileName == "")
                    {
                        profilresim = resimadimiz.ToString();
                    }
                    else
                    {
                        try
                        {
                            File.Delete(resimyolumuz.ToString());
                        }
                        catch
                        {

                        }
                        string resimyolu = Application.StartupPath + "\\profil\\" + tarih + " " + sn + "." + dialog.SafeFileName;
                        FileInfo fi = new FileInfo(dialog.FileName);
                        fi.CopyTo(resimyolu);
                        profilresim = tarih + " " + sn + "." + dialog.SafeFileName;



                    }
                    try
                    {
                        baglanti.Open();
                        OleDbCommand sorgu = new OleDbCommand("UPDATE kullanıcılar SET kuladi=@kuladi,adı=@adı,soyadı=@soyadı,  " +
                            "meslegi=@meslegi,tel=@tel,adres=@adres,resim=@resim  " +
                            "WHERE id like'" + kulid.ToString() + "'", baglanti);
                        sorgu.Parameters.AddWithValue("kuladi", textEdit6.Text);
                        sorgu.Parameters.AddWithValue("adı", textEdit1.Text);
                        sorgu.Parameters.AddWithValue("soyadı", textEdit2.Text);
                        sorgu.Parameters.AddWithValue("meslegi", textEdit3.Text);
                        sorgu.Parameters.AddWithValue("tel", textEdit4.Text);
                        sorgu.Parameters.AddWithValue("adres", memoEdit1.Text);
                        sorgu.Parameters.AddWithValue("resim", profilresim.ToString());
                        if (sorgu.ExecuteNonQuery() == 1)
                        {
                            XtraMessageBox.Show("Güncelleme işlemi başarılı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            Close();
                        }
                        else
                        {
                            XtraMessageBox.Show("Güncelleme işlemi başarısız", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                        }
                        baglanti.Close();
                    }
                    catch
                    {

                    }

                }
                catch
                {

                }
            }


        }
        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            guncelle();
        } 

        private void pictureEdit1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                DialogResult dr = new DialogResult();
                dialog.Filter="(*jpg)|*.jpg|(*png)|*.png";
                dr = dialog.ShowDialog();
                pictureEdit1.Image = Image.FromFile(dialog.FileName);

            }
            catch
            { 

            }

        }      
        
 
    }
}