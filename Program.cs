using System.Text;

namespace Fuvar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader(path: "./Data/fuvar.csv", encoding: Encoding.UTF8);
            sr.ReadLine();
            List<Adatok> adatok = new List<Adatok>();

            string sor;
            while ((sor = sr.ReadLine()) != null)
            {
                adatok.Add(new Adatok(sor));
            }

            //1
            Console.WriteLine("3. feladat: " + adatok.Count() + " fuvar");

            //2
            double bevetel = 0;
            int fuvarszam = 0;
            foreach (Adatok adat in adatok)
            {
                if (adat.azonosito == 6185)
                {
                    bevetel += adat.viteldij + adat.borravalo;
                    fuvarszam++;
                }
            }
            Console.WriteLine("4. feladat: " + fuvarszam + " fuvar alatt: " + bevetel + "$");

            //3
            List<string> fizetesmodok = adatok.Select(x => x.fizetesModja).Distinct().ToList();
            Console.WriteLine("5. feladat:");
            foreach (string mod in fizetesmodok)
            {
                int db = adatok.Where(x => x.fizetesModja == mod).Count();
                Console.WriteLine("\t" + mod + ": " + db + " fuvar");
            }

            //4
            double osszkm = Math.Round(adatok.Sum(x => x.tavolsag) * 1.6, 2);
            Console.WriteLine("6. feladat: " + osszkm + "km");

            //5
            double max = adatok.Max(x => x.idotartam);
            Console.WriteLine("7. feladat: Leghosszabb fuvar:");
            foreach (Adatok adat in adatok)
            {
                if (adat.idotartam == max)
                {
                    Console.WriteLine("\tFuvar hossza: " + adat.idotartam + " másodperc");
                    Console.WriteLine("\tTaxi azonosító: " + adat.azonosito);
                    Console.WriteLine("\tMegtett távolság: " + Math.Round(adat.tavolsag * 1.6, 1) + " km");
                    Console.WriteLine("\tViteldíj: " + adat.viteldij + "$");
                    break;
                }
            }

            //6
            List<Adatok> hibak = adatok.Where(x => x.tavolsag == 0 && x.idotartam > 0 && x.viteldij > 0).OrderBy(x => x.indulas).ToList();

            StreamWriter sw = new StreamWriter("./Data/hibak.txt", append: false);

            sw.WriteLine("taxi_id;indulas;idotartam;tavolsag;vetelidij;borravalo;fizetes_modja");
            foreach (Adatok adat in hibak)
            {
                sw.WriteLine(adat.azonosito + ";" + adat.indulas + ";" + adat.idotartam + ";" + adat.tavolsag + ";" + adat.viteldij + ";" + adat.borravalo + ";" + adat.fizetesModja);
            }
            sw.Close();
            Console.WriteLine("8. feladat: hibak.txt");
        }
    }
}
