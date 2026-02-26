using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

namespace csokolade
{
    public class Csokolade
    {
        public string Nev {  get; set; }
        public string Kategoria { get; set; }
        public string Iz { get; set; }
        public int Tomeg { get; set; }
        public double Ar {  get; set; }
        public bool Alkoholos { get; set; }
        public bool Vegans { get; set; }


        public override string ToString()
        {
            return $"{Nev} - {Ar.ToString(CultureInfo.InvariantCulture)} EUR";
        }

        public List<Csokolade> ReadAll()
        {
            List<Csokolade> csokaladek = new List<Csokolade>();

            using(var sr = new StreamReader("csokoladek.csv"))
            {
                string header = sr.ReadLine();
                string line;

                while((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(';');

                    Csokolade csokolade = new Csokolade
                    {
                        Nev = data[0],
                        Kategoria = data[1],
                        Iz = data[2],
                        Tomeg = int.Parse(data[3]),
                        Ar = double.Parse(data[4], CultureInfo.InvariantCulture),
                        Alkoholos = data[5] == "igen",
                        Vegans = data[6] == "igen"
                    };
                    csokaladek.Add(csokolade);
                }
            }
            return csokaladek;
        }
    }
}
