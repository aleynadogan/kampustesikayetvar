using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kampustesikayetvar
{
    public class akademisyen
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Sehir { get; set; }
        public string Bolum { get; set; }

        // Yorumları ve puanları tutacak listeler
        public List<string> Yorumlar = new List<string>();
        public List<int> Puanlar = new List<int>();

        public static List<akademisyen> HocaListesi = new List<akademisyen>();
    }

}