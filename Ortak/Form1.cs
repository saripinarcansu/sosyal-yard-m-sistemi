using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
using DevExpress.XtraEditors;
using Ini;

namespace Belediyem
{
    public partial class Giris : DevExpress.XtraEditors.XtraForm
    {
        public Giris()
        {
            InitializeComponent();
        }
        static IniFile iniAyar = new IniFile(Application.StartupPath.ToString()+"\\Hatırla.Ini");
        public string baglantıcumlecigi;
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|Data.mdb");
        private void Giris_Load(object sender, EventArgs e)
        {
            if (iniAyar.IniReadValue("Hatırla", "Kullanıcı Adı") == "")
            {
                checkEdit1.Checked = false;
            }
            else
            {
                checkEdit1.Checked = true;
                textEdit1.Text = iniAyar.IniReadValue("Hatırla", "Kullanıcı Adı");
                textEdit2.Text = iniAyar.IniReadValue("Hatırla", "Kullanıcı Şifresi");
            }
            rondomdeger();            
        }
        int ilksayı, sonsayı,sonuc;
        public void rondomdeger()
        {
            Random rdm = new Random();
            ilksayı = rdm.Next(0, 10);
            sonsayı = rdm.Next(0, 10);
            sonuc = ilksayı + sonsayı;
            labelControl1.Text=ilksayı.ToString() +" + " +sonsayı.ToString() +" =? ";
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            baglantıcumlecigi = baglanti.ConnectionString.ToString();
            OleDbCommand cmd = baglanti.CreateCommand();
            cmd.CommandText = string.Format("select * from kullanıcılar where kuladi ='{0}' and sifre='{1}'", textEdit1.Text, textEdit2.Text);
            OleDbDataReader oku = cmd.ExecuteReader();
            if (textEdit1.Text == "" || textEdit2.Text == "")
            {
                XtraMessageBox.Show("Kullanıcı Adı Veya Şifre Boş Geçilemez", "Uyarı...");
            }
            else if (oku.Read())
            {
                string kullaniciid = oku["id"].ToString();
                if (sonuc.ToString() != textEdit3.Text)
                {
                    XtraMessageBox.Show("İşlemi Yanlış Girdiniz", "Uyarı...");
                    rondomdeger();
                }
                else
                {
                    if (checkEdit1.Checked == true)
                    {
                        iniAyar.IniWriteValue("Hatırla", "Kullanıcı Adı", textEdit1.Text);
                        iniAyar.IniWriteValue("Hatırla", "Kullanıcı Şifresi", textEdit2.Text);
                    }
                    else
                    {
                        iniAyar.IniWriteValue("Hatırla", "Kullanıcı Adı", "");
                        iniAyar.IniWriteValue("Hatırla", "Kullanıcı Şifresi", "");
                    }
                    Anaform ac = new Anaform(baglantıcumlecigi, kullaniciid);
                    Giris.ActiveForm.Visible = false;
                    ac.ShowDialog();
                }
            }
            else
            {
                XtraMessageBox.Show("Kullanıcı Adı Veya Şifre Hatalı", "Uyarı...");
            }
            baglanti.Close();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            textEdit1.Text = "";
            textEdit2.Text = "";
        }

        
    }
}
