using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NetworkHelper;
using ConsoleTableExt;

namespace konyvtar
{
    internal class Program
    {
        static List<Konyvek> lista = new List<Konyvek>();
        static string url = "http://localhost:3000/";

        static void Main(string[] args)
        {
            Betolt();
            Elso();
            Masodik();
            Harmadik();
            Negyedik();


            Console.ReadKey();
        }

        private static void Negyedik()
        {
            Console.WriteLine("Leírás hossza (első könyv) :");
            Console.WriteLine(lista[0].LeirasHossz());

        }

        private static void Harmadik()
        {
            Console.Write("Keresés: ");
            string szo = Console.ReadLine().ToLower();

            var keresettlista = lista.Where(x =>
                x.konyv_cim.ToLower().Contains(szo) ||
                x.szerzo.ToLower().Contains(szo) ||
                x.leiras.ToLower().Contains(szo) ||
                x.kategoria_nev.ToLower().Contains(szo)
            ).ToList();

            if (keresettlista.Any())
                ConsoleTableBuilder.From(keresettlista).ExportAndWriteLine();
            else
                Console.WriteLine("Nincs találat :(");

        }

        private static void Masodik()
        {
            var kategoriakdb = lista.GroupBy(x => x.kategoria_nev)
             .Select(x => new { Kat = x.Key, Db = x.Count() }).ToList();

            Console.WriteLine("Kategóriák:");
            ConsoleTableBuilder.From(kategoriakdb).ExportAndWriteLine();

        }

        private static void Elso()
        {
            var dragakonyvek = lista.Where(x => x.ar >= 5000)
             .Select(x => new { x.konyv_cim, x.ar }).ToList();

            Console.WriteLine("Drága könyvek:");
            ConsoleTableBuilder.From(dragakonyvek).ExportAndWriteLine();

        }

        private static void Betolt()
        {
            lista = Backend.GET(url + "konyvek").Send().As<List<Konyvek>>();
            //ConsoleTableBuilder.From(lista).ExportAndWriteLine();
            //Console.WriteLine(lista[0].LeirasHossz());
        }
    }
}
