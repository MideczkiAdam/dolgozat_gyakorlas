using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fuvar
{
    internal class Adatok
    {
        public int azonosito;
        public DateTime indulas;
        public int idotartam;
        public double tavolsag;
        public double viteldij;
        public double borravalo;
        public string fizetesModja;

        public Adatok(string sor)
        {
            var adat = sor.Split(';');
            this.azonosito = int.Parse(adat[0]);
            this.indulas = DateTime.Parse(adat[1]);
            this.idotartam = int.Parse(adat[2]);
            this.tavolsag = double.Parse(adat[3]);
            this.viteldij = double.Parse(adat[4]);
            this.borravalo = double.Parse(adat[5]);
            this.fizetesModja = adat[6];
        }
    }
}
