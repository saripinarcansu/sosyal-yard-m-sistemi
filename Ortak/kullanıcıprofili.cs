using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Belediyem
{
    public partial class kullanıcıprofili : DevExpress.XtraEditors.XtraForm
    {
        public string baglanticümlecigi, kullaniciid;
        public kullanıcıprofili(string baglanticümlem, string kulidim)
        {
            InitializeComponent();
            baglanticümlecigi = baglanticümlem;
            kullaniciid = kulidim;
        }
        public OleDbConnection baglanti = new OleDbConnection();
        public void kulbilgileri()
        {
            baglanti.Open();
            OleDbCommand cmd = new OleDbCommand("SELECT * FROM kullanıcılar WHERE id like '" + kullaniciid + "' ", baglanti);
            OleDbDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {                
                labelControl5.Text =  oku["adı"].ToString() +  oku["soyadı"].ToString();
                labelControl6.Text = oku["tel"].ToString();
                labelControl7.Text = oku["meslegi"].ToString();
                labelControl8.Text = oku["adres"].ToString();
                string yol = Path.Combine(Application.StartupPath, "profil", oku["resim"].ToString());

                if (File.Exists(yol))
                {
                    pictureBox1.Image = Image.FromFile(yol);
                }
                else
                {
                    MessageBox.Show("Resim dosyası bulunamadı: " + yol);
                }
            }
            oku.Close();
            baglanti.Close();
        }
        private void kullanıcıprofili_Load(object sender, EventArgs e)
        {
            baglanti.ConnectionString = baglanticümlecigi.ToString();
            kulbilgileri();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            şifreislemi ac = new şifreislemi(baglanticümlecigi, kullaniciid);
            ac.ShowDialog();
        }
    }
}