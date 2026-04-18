using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace konyvtar
{
    public class Konyvek
    {
        public int konyv_id { get; set; }
        public string konyv_cim { get; set; }
        public string szerzo { get; set; }
        public int kiadas_ev { get; set; }
        public int oldalszam { get; set; }
        public int ar { get; set; }
        public string leiras { get; set; }
        public int kategoria_id { get; set; }
        public string kategoria_nev { get; set; }

        public int LeirasHossz()
        {
            return leiras.Replace(" ", "").Length;
        }

    }
}
