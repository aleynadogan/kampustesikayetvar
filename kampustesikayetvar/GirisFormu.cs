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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAkademisyen_Click(object sender, EventArgs e)
        {
            KayitFormu kf = new KayitFormu();

            
            kf.KullaniciTipi = "Akademisyen";

           
            kf.Show();
            this.Hide();
        }

        private void btnOgrenci_Click(object sender, EventArgs e)
        {
            KayitFormu kf = new KayitFormu();
            kf.KullaniciTipi = "Öğrenci"; // Formu açarken "Gelen kişi öğrenci" dedik.
            kf.Show();
            this.Hide();
        }
    }
}
