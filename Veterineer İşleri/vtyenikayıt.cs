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
    public partial class vtyenikayıt : DevExpress.XtraEditors.XtraForm
    {
        public string baglanticümlecigi, güncelleid,durum;
        public vtyenikayıt(string baglanticümlem, string güncelleidim, string durumum)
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
            OleDbCommand cmd = new OleDbCommand("SELECT * FROM vthayvankartı where id like '" + güncelleid + "'  ", baglanti);
            OleDbDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                textEdit1.Text = oku["küpeno"].ToString();
                cinsi.EditValue = oku["cinsi"].ToString();
                textEdit3.Text = oku["sahipadsoyad"].ToString();
                textEdit4.Text = oku["sahiptel"].ToString();
                dateEdit1.Text = oku["sahiptar"].ToString();
                textEdit5.Text = oku["sahipmail"].ToString();
                memoEdit1.Text = oku["sahipadres"].ToString();              
                if (oku["cinsiyet"].ToString() == "0")
                {
                    radioGroup2.SelectedIndex = 0;
                }
                else if (oku["cinsiyet"].ToString() == "1")
                {
                    radioGroup3.SelectedIndex = 1;
                }                
                if (oku["sahiplikdurum"].ToString() == "0")
                {
                    radioGroup3.SelectedIndex = 0;
                }               
                
            }
            oku.Close();
            baglanti.Close();
        }
        public void hayvancinsi()
        {
            baglanti.Open();
            string sorgu = "SELECT * FROM vthayvancinsi ORDER BY id DESC";
            OleDbCommand cmd = new OleDbCommand(sorgu, baglanti);
            OleDbDataReader oku = null;
            oku = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("id", typeof(string));
            dt.Columns.Add("hayvancinsi", typeof(string));
            dt.Load(oku);
            cinsi.Properties.ValueMember = "id";
            cinsi.Properties.DisplayMember = "hayvancinsi";
            cinsi.Properties.DataSource = dt;
            oku.Close();
            baglanti.Close();
        }

        private void syyenikayıt_Load(object sender, EventArgs e)
        {
            baglanti.ConnectionString = baglanticümlecigi.ToString();
            hayvancinsi();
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
            if (textEdit1.Text == "" || cinsi.EditValue == "" )
            {
                XtraMessageBox.Show("Yıldız İle Gösterilen Alanlar \n Boş Geçilemez Lütfen Doldurunuz", "Uyarı...");
            }
            else
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("INSERT INTO vthayvankartı (küpeno,cinsi,cinsiyet,sahiplikdurum,sahipadsoyad,sahiptel,sahiptar,sahipmail,sahipadres,aktif) values (@tküpeno,@cinsi,@cinsiyet,@sahiplikdurum,@sahipadsoyad,@sahiptel,@sahiptar,@sahipmail,@sahipadres,@aktif)", baglanti);
                cmd.Parameters.Add("küpeno", OleDbType.VarChar).Value = textEdit1.Text;
                cmd.Parameters.Add("cinsi", OleDbType.VarChar).Value = cinsi.EditValue;
                cmd.Parameters.Add("cinsiyet", OleDbType.VarChar).Value = radioGroup2.SelectedIndex.ToString();
                cmd.Parameters.Add("sahiplikdurum", OleDbType.VarChar).Value = radioGroup3.SelectedIndex.ToString();
                cmd.Parameters.Add("sahipadsoyad", OleDbType.VarChar).Value = textEdit3.Text;
                cmd.Parameters.Add("sahiptel", OleDbType.VarChar).Value = textEdit4.Text;
                cmd.Parameters.Add("sahiptar", OleDbType.VarChar).Value = dateEdit1.Text;
                cmd.Parameters.Add("sahipmail", OleDbType.VarChar).Value = textEdit5.Text;
                cmd.Parameters.Add("sahipadres", OleDbType.VarChar).Value = memoEdit1.Text;               
                cmd.Parameters.Add("aktif", OleDbType.VarChar).Value = "1";                
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Hayvan Kartı Oluşturuldu", "Bilgi...");
                    Close();
                }
                else
                {
                    XtraMessageBox.Show("Hayvan Kartı Oluşturulamadı", "Hata...");
                }
            }
        }
        public void güncelle()
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE vthayvankartı SET küpeno=@küpeno,cinsi=@cinsi,cinsiyet=@cinsiyet,sahiplikdurum=@sahiplikdurum,sahipadsoyad=@sahipadsoyad,sahiptel=@sahiptel,sahiptar=@sahiptar,sahipmail=@sahipmail,sahipadres=@sahipadres WHERE id like '" + güncelleid + "' ", baglanti);
                cmd.Parameters.AddWithValue("küpeno", textEdit1.Text);
                cmd.Parameters.AddWithValue("cinsi", cinsi.EditValue);
                cmd.Parameters.AddWithValue("cinsiyet", radioGroup2.SelectedIndex.ToString());
                cmd.Parameters.AddWithValue("sahiplikdurum", radioGroup3.SelectedIndex.ToString());
                cmd.Parameters.AddWithValue("sahipadsoyad", textEdit3.Text);
                cmd.Parameters.AddWithValue("sahiptel", textEdit4.Text);
                cmd.Parameters.AddWithValue("sahiptar", dateEdit1.Text);
                cmd.Parameters.AddWithValue("sahipmail", textEdit5.Text);
                cmd.Parameters.AddWithValue("sahipadres", memoEdit1.Text);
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

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            vthayvanislemtip ac = new vthayvanislemtip(baglanticümlecigi);
            ac.ShowDialog();
        }
    }
}