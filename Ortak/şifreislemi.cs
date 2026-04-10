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
    public partial class şifreislemi : DevExpress.XtraEditors.XtraForm
    {
        public string baglanticümlecigi, kullaniciid;
        public şifreislemi(string baglanticümlem, string kulidim)
        {
            InitializeComponent();
            baglanticümlecigi = baglanticümlem;
            kullaniciid = kulidim;
        }
        public OleDbConnection baglanti = new OleDbConnection();
        public string eskisifre;
        public void kulbilgileri()
        {
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand("SELECT * FROM kullanıcılar WHERE id like '" + kullaniciid + "' ", baglanti);
            OleDbDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {              
               eskisifre = oku["sifre"].ToString();
            }
            oku.Close();
            baglanti.Close();
        }
        private void şifreislemi_Load(object sender, EventArgs e)
        {
            baglanti.ConnectionString = baglanticümlecigi.ToString();
            kulbilgileri();
        }

        private void textEdit2_EditValueChanged(object sender, EventArgs e)
        {
            if (textEdit2.Text == textEdit3.Text)
            {
                labelControl4.Visible = true;
                simpleButton1.Enabled = true;
                labelControl4.Text = "Şifre Eşleşiyor...";
                labelControl4.ForeColor = Color.Green;
            }
            else
            {
                labelControl4.Visible = true;
                simpleButton1.Enabled = false;
                labelControl4.Text = "Şifre Eşleşmiyor...";
                labelControl4.ForeColor = Color.Red;
            }
        }

        private void textEdit3_EditValueChanged(object sender, EventArgs e)
        {
            if (textEdit2.Text == textEdit3.Text)
            {
                labelControl4.Visible = true;
                simpleButton1.Enabled = true;
                labelControl4.Text = "Şifre Eşleşiyor...";
                labelControl4.ForeColor = Color.Green;
            }
            else
            {
                labelControl4.Visible = true;
                simpleButton1.Enabled = false;
                labelControl4.Text = "Şifre Eşleşmiyor...";
                labelControl4.ForeColor = Color.Red;
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Close();
        } 
        public void güncelle()
        {
            try
            {
                if (eskisifre.ToString() == textEdit1.Text)
                {
                    baglanti.Open();
                    OleDbCommand cmd = new OleDbCommand("UPDATE kullanıcılar SET sifre=@sifre WHERE id like'" + kullaniciid + "'", baglanti);
                    cmd.Parameters.AddWithValue("sifre", textEdit2.Text);
                    cmd.ExecuteNonQuery();
                    XtraMessageBox.Show("Yeni Şifreniz Kaydedildi...", "Bilgi");
                    baglanti.Close();
                    Close();
                }
                else
                {
                    XtraMessageBox.Show("Eski Şifrenizi Hatalı Girdiniz Lütfen Tekrar Deneyiniz", "Hata");
                }
            }
            catch
            {
                baglanti.Close();
            }
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            güncelle();
        }
    }
}