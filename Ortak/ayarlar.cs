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
    public partial class ayarlar : DevExpress.XtraEditors.XtraForm
    {
        public string baglanticümlecigi, kullaniciid;
        public ayarlar(string baglanticümlem, string kulidim)
        {
            InitializeComponent();
            baglanticümlecigi = baglanticümlem;
            kullaniciid = kulidim;
        }
        public OleDbConnection baglanti = new OleDbConnection();
        private void ayarlar_Load(object sender, EventArgs e)
        {
            baglanti.ConnectionString = baglanticümlecigi.ToString();
            yükle();
        }
        public void yükle()
        {
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand("SELECT * FROM sirket  ", baglanti);
            OleDbDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                textEdit1.Text = oku["sirketadi"].ToString();
                textEdit2.Text = oku["vergidairesi"].ToString();
                textEdit3.Text = oku["vergino"].ToString();
                textEdit4.Text = oku["tel"].ToString();
                textEdit5.Text = oku["fax"].ToString();
                textEdit6.Text = oku["mail"].ToString();
                if (oku["yedek"].ToString() == "Alınsın")
                {
                    checkEdit1.Checked = true;
                    labelControl8.Text = oku["dizin"].ToString();
                }
                else
                {
                    checkEdit1.Checked = false;
                    labelControl8.Text = "";
                }

               
            }
            oku.Close();
            baglanti.Close();
        }
        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE sirket SET sirketadi=@sirketadi,vergidairesi=@vergidairesi,vergino=@vergino,tel=@tel,fax=@fax,mail=@mail,yedek=@yedek,dizin=@dizin ", baglanti);
                cmd.Parameters.AddWithValue("sirketadi", textEdit1.Text);
                cmd.Parameters.AddWithValue("vergidairesi", textEdit2.Text);
                cmd.Parameters.AddWithValue("vergino", textEdit3.Text);
                cmd.Parameters.AddWithValue("tel", textEdit4.Text);
                cmd.Parameters.AddWithValue("fax", textEdit5.Text);
                cmd.Parameters.AddWithValue("mail", textEdit6.Text);
                if (checkEdit1.Checked == true)
                {
                    cmd.Parameters.AddWithValue("yedek", "Alınsın");
                }
                else
                {
                    cmd.Parameters.AddWithValue("yedek", "Alınmasın");
                }
                if (checkEdit1.Checked == true)
                {
                    cmd.Parameters.AddWithValue("dizin", labelControl8.Text);
                }
                else
                {
                    cmd.Parameters.AddWithValue("dizin", "");
                }
                if (cmd.ExecuteNonQuery() == 1)
                {
                    XtraMessageBox.Show("Kayıt Yapıldı...", "Bilgi...");
                    Close();
                }
                else
                {
                    XtraMessageBox.Show("Kayıt Yapılamadı...", "Hata...");
                }
                baglanti.Close();
            }
            catch
            {
                baglanti.Close();
            }
        }

        private void checkEdit1_MouseDown(object sender, MouseEventArgs e)
        {
            if (checkEdit1.Checked == false)
            {
                FolderBrowserDialog fdb = new FolderBrowserDialog();
                if (fdb.ShowDialog() == DialogResult.OK)
                {
                    labelControl8.Text = fdb.SelectedPath.ToString();
                    checkEdit1.Checked = true;
                }
            }
        }
    }
}