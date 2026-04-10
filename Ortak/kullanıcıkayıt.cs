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
    public partial class kullanıcıkayıt : DevExpress.XtraEditors.XtraForm
    {
        public string baglanticümlecigi, kullaniciid;
        public kullanıcıkayıt(string baglanticümlem, string kulidim)
        {
            InitializeComponent();
            baglanticümlecigi = baglanticümlem;
            kullaniciid = kulidim;
        }
        public OleDbConnection baglanti = new OleDbConnection();
        private void kullanıcıkayıt_Load(object sender, EventArgs e)
        {
            baglanti.ConnectionString = baglanticümlecigi.ToString();
        }
        string profiladi;     
        public void kaydet()
        {
            DateTime date=DateTime.Now;
            string saat=date.Hour.ToString();
            string dakika=date.Minute.ToString();
            string saniye=date.Second.ToString();
            profiladi = saat + "." + dakika + "." + saniye + "." + diolog.SafeFileName;
            try
            {
                string resimyolu = Application.StartupPath + "\\profil\\" + profiladi + diolog.SafeFileName;
                FileInfo fi = new FileInfo(diolog.FileName);
                fi.CopyTo(resimyolu);
            }
            catch
            {
            }
            if (textEdit1.Text == "" || textEdit2.Text == "" || textEdit3.Text == "" || textEdit4.Text=="")
            {
                XtraMessageBox.Show("Yıldız İle Gösterilen Alanlar \n Boş Geçilemez Lütfen Doldurunuz", "Uyarı...");
            }
            else
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("INSERT INTO kullanıcılar (kuladi,sifre,adı,soyadı,meslegi,adres,tel,resim) values (@kuladi,@sifre,@adı,@soyadı,@meslegi,@adres,@tel,@resim)", baglanti);
                cmd.Parameters.Add("kuladi", OleDbType.VarChar).Value = textEdit1.Text;
                cmd.Parameters.Add("sifre", OleDbType.VarChar).Value = textEdit2.Text;
                cmd.Parameters.Add("adı", OleDbType.VarChar).Value = textEdit3.Text;
                cmd.Parameters.Add("soyadı", OleDbType.VarChar).Value = textEdit4.Text;
                cmd.Parameters.Add("meslegi", OleDbType.VarChar).Value = textEdit6.Text;
                cmd.Parameters.Add("adres", OleDbType.VarChar).Value = memoEdit1.Text;
                cmd.Parameters.Add("tel", OleDbType.VarChar).Value = textEdit7.Text;
                if (diolog.SafeFileName == "")
                {
                    cmd.Parameters.Add("resim", OleDbType.VarChar).Value = "";
                }
                else
                {
                    cmd.Parameters.Add("resim", OleDbType.VarChar).Value = profiladi.ToString();
                }
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Kullanıcı Kaydı Yapıldı", "Bilgi...");
                    Close();                    
                }
                else
                {
                    XtraMessageBox.Show("Kullanıcı Kaydı Yapılamadı", "Hata...");
                }
            }
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            kaydet();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Close();
        }
        OpenFileDialog diolog = new OpenFileDialog();
        private void pictureEdit1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            DialogResult dr = new DialogResult();
            diolog.Filter = "(*jpg)|*.jpg|(*png)|*.png";
            dr = diolog.ShowDialog();
            pictureEdit1.Image = Image.FromFile(diolog.FileName);
        }
        int gizle = 1;
        private void simpleButton6_Click(object sender, EventArgs e)
        {
            if (gizle == 0)
            {
                textEdit2.Properties.PasswordChar='*';
                gizle = 1;
            }
            else if (gizle == 1)
            {

                textEdit2.Properties.PasswordChar='\0';
                gizle = 0;
            }

        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            Random rdm = new Random();
            textEdit2.Text = rdm.Next(9999999, 99999999).ToString();
        }
    }
}