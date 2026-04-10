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
    public partial class syyenikayıt : DevExpress.XtraEditors.XtraForm
    {
        public string baglanticümlecigi, güncelleid,durum;
        public syyenikayıt(string baglanticümlem, string güncelleidim, string durumum)
        {
            InitializeComponent();
            baglanticümlecigi = baglanticümlem;
            güncelleid = güncelleidim;
            durum = durumum;
        }
        public OleDbConnection baglanti = new OleDbConnection();
        public void doldur()
        {
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand("SELECT * FROM syardımkartı where id like '" + güncelleid + "'  ", baglanti);
            OleDbDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                textEdit1.Text = oku["tc"].ToString();
                textEdit2.Text = oku["adı"].ToString();
                textEdit3.Text = oku["soyadı"].ToString();
                textEdit4.Text = oku["tel"].ToString();
                textEdit5.Text = oku["mail"].ToString();
                memoEdit1.Text = oku["adres"].ToString();
                dateEdit1.Text = oku["dogtar"].ToString();
                textEdit6.Text = oku["gelir"].ToString();
                if (oku["medenidurum"].ToString() == "0")
                {
                    radioGroup1.SelectedIndex = 0;
                }
                else if (oku["medenidurum"].ToString() == "1")
                {
                    radioGroup1.SelectedIndex = 1;
                }
                else if (oku["medenidurum"].ToString() == "2")
                {
                    radioGroup1.SelectedIndex = 2;
                }
                if (oku["cinsiyet"].ToString() == "0")
                {
                    radioGroup2.SelectedIndex = 0;
                }
                else if (oku["cinsiyet"].ToString() == "1")
                {
                    radioGroup2.SelectedIndex = 1;
                }
                if (oku["uyruk"].ToString() == "0")
                {
                    radioGroup3.SelectedIndex = 0;
                }
                else if (oku["uyruk"].ToString() == "1")
                {
                    radioGroup3.SelectedIndex = 1;
                }
                
            }
            oku.Close();
            baglanti.Close();
        }
        private void syyenikayıt_Load(object sender, EventArgs e)
        {
            baglanti.ConnectionString = baglanticümlecigi.ToString();
            if (durum == "0")
            {
                simpleButton1.Text = "Kaydet";
            }
            else if (durum == "1")
            {
                simpleButton1.Text = "Güncelle";
                doldur();
            }
        }
        public void kaydet()
        {
            if (textEdit1.Text == "" || textEdit2.Text == "" || textEdit3.Text == "" || textEdit4.Text == "")
            {
                XtraMessageBox.Show("Yıldız İle Gösterilen Alanlar \n Boş Geçilemez Lütfen Doldurunuz", "Uyarı...");
            }
            else
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("INSERT INTO syardımkartı (tc,adı,soyadı,tel,mail,adres,dogtar,gelir,medenidurum,cinsiyet,uyruk,aktif) values (@tc,@adı,@soyadı,@tel,@mail,@adres,@dogtar,@gelir,@medenidurum,@cinsiyet,@uyruk,@aktif)", baglanti);
                cmd.Parameters.Add("tc", OleDbType.VarChar).Value = textEdit1.Text;
                cmd.Parameters.Add("adı", OleDbType.VarChar).Value = textEdit2.Text;
                cmd.Parameters.Add("soyadı", OleDbType.VarChar).Value = textEdit3.Text;
                cmd.Parameters.Add("tel", OleDbType.VarChar).Value = textEdit4.Text;
                cmd.Parameters.Add("mail", OleDbType.VarChar).Value = textEdit5.Text;
                cmd.Parameters.Add("adres", OleDbType.VarChar).Value = memoEdit1.Text;
                cmd.Parameters.Add("dogtar", OleDbType.VarChar).Value = dateEdit1.Text;
                cmd.Parameters.Add("gelir", OleDbType.VarChar).Value = textEdit6.Text;
                cmd.Parameters.Add("medenidurum", OleDbType.VarChar).Value = radioGroup1.SelectedIndex.ToString();
                cmd.Parameters.Add("cinsiyet", OleDbType.VarChar).Value = radioGroup1.SelectedIndex.ToString();
                cmd.Parameters.Add("uyruk", OleDbType.VarChar).Value = radioGroup1.SelectedIndex.ToString();
                cmd.Parameters.Add("aktif", OleDbType.VarChar).Value = "1";                
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Kişi Kartı Oluşturuldu", "Bilgi...");
                    Close();
                }
                else
                {
                    XtraMessageBox.Show("Kişi Kartı Oluşturulamadı", "Hata...");
                }
            }
        }
        public void güncelle()
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE syardımkartı SET adı=@adı,soyadı=@soyadı,tc=@tc,uyruk=@uyruk,tel=@tel,adres=@adres,mail=@mail,dogtar=@dogtar,medenidurum=@medenidurum,cinsiyet=@cinsiyet,gelir=@gelir WHERE id like '" + güncelleid + "' ", baglanti);
                cmd.Parameters.AddWithValue("adı", textEdit2.Text);
                cmd.Parameters.AddWithValue("soyadı", textEdit3.Text);
                cmd.Parameters.AddWithValue("tc", textEdit1.Text);
                cmd.Parameters.AddWithValue("uyruk", radioGroup3.SelectedIndex.ToString());
                cmd.Parameters.AddWithValue("tel", textEdit4.Text);
                cmd.Parameters.AddWithValue("adres", memoEdit1.Text);
                cmd.Parameters.AddWithValue("mail", textEdit5.Text);
                cmd.Parameters.AddWithValue("dogtar", dateEdit1.Text);
                cmd.Parameters.AddWithValue("medenidurum", radioGroup1.SelectedIndex.ToString());
                cmd.Parameters.AddWithValue("cinsiyet", radioGroup3.SelectedIndex.ToString());
                cmd.Parameters.AddWithValue("gelir", textEdit6.Text);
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
            Close();
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (durum == "0")
            {
                kaydet();
            }
            else if (durum == "1")
            {
                güncelle();
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}