using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teszt
{
    
    internal class Program
    {
        
        static void Main(string[] args)
        {
            List<Teszt> ljatekok = new List<Teszt>();
            FileStream fs = new FileStream("videogames.csv", FileMode.Open);
            StreamReader sr = new StreamReader(fs);
           
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                Teszt jatek = new Teszt(sr.ReadLine());
                ljatekok.Add(jatek);
            }
            sr.Close();
            fs.Close();

            //1.
            int darab = ljatekok.Count(jatek => jatek.ertekeles > 4.5);
            Console.WriteLine(darab);

            //2.
            int jatekosbazis = ljatekok.Max(jatek => jatek.aktivjatekosok);
            Console.WriteLine(jatekosbazis);

            //3
            Teszt Jatek2021elott = ljatekok.FirstOrDefault(jatek => jatek.kiadasdatum < new DateTime(2020, 1, 1));
            if (Jatek2021elott != null)
            {
                Console.WriteLine("Nincs ilyen játék");
            }
            else
            {
                Console.WriteLine("Van ilyen játék");
            }

            //4
            float atlagertekeles = ljatekok.Average(jatek => jatek.ertekeles);
            Console.WriteLine("A játékok átlag értékelése: {0}",atlagertekeles);

            //5.
            var vanilyenjatek = ljatekok.Find(jatek => jatek.cim == "Cyber City 2077");
            Console.WriteLine("Van ilyen játék: {0}", vanilyenjatek.cim);

            //6.
            List<Teszt> OsszesRpg = ljatekok.Where(jatek => jatek.mufaj == "RPG").ToList();
            foreach (var jatek in OsszesRpg)
            {
                Console.WriteLine("Az RPG játék címe: {0}",jatek.cim);
            }

            List<Teszt> haromnagyertekeles = ljatekok.OrderByDescending(jatek => jatek.ertekeles).Take(3).ToList();
            foreach (var jatek in haromnagyertekeles)
            {
                Console.WriteLine("A játék címe: {0}, értékelése: {1}", jatek.cim, jatek.ertekeles);
            }
        }
    }
}
