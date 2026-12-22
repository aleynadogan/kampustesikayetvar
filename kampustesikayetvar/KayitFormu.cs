using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kampustesikayetvar
{
    public partial class KayitFormu : Form

    {
        public string KullaniciTipi; 
    
        public KayitFormu()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        
            // 1. ADIM: Ayrım yapıyoruz
            if (this.KullaniciTipi == "Akademisyen")
            {
                // Gelen kişi hocaysa Akademisyen nesnesini doldur
                akademisyen yeniHoca = new akademisyen();
                yeniHoca.Ad = textBox1.Text; // Senin tasarımındaki kutu ismi neyse o
                yeniHoca.Soyad = textBox2.Text;

                MessageBox.Show("Akademisyen kaydı sisteme eklendi!");
            }
            else if (this.KullaniciTipi == "Öğrenci")
            {
                // Gelen kişi öğrenciyse sadece hoş geldin de, listeye ekleme
                MessageBox.Show("Hoş geldin öğrenci " + textBox1.Text + "!");
            }

            // 2. ADIM: Her iki kullanıcıyı da ana sayfaya (Form1) yolla
            Form1 anaEkran = new Form1();
            anaEkran.Show();
            this.Hide();
        }
    }
    
}
