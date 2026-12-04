using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teszt
{
    internal class Teszt
    {
        

        public string cim { get; set; }
        public string mufaj { get; set; }
        public DateTime kiadasdatum { get; set; }
        public int aktivjatekosok { get; set; }
        public float ertekeles { get; set; }

        public Teszt(string sor)
        {
            string[] adatok = sor.Split(',');
            cim = adatok[0];
            mufaj = adatok[1];
            kiadasdatum = DateTime.Parse(adatok[2]);
            aktivjatekosok = int.Parse(adatok[3]);
            ertekeles = float.Parse(adatok[4].Replace('.', ','));
        }
    }
}
