using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecupStatGoDouble
{
    public enum Couleurs { Vert, Rouge, Noir,Rien};
    public class Tirage
    {
        public int Round { get; set; }
        public int Numero { get; set; }
        public Couleurs Couleur { get; set; }

        public DateTime Date { get; set; }


    }

    public class Bet
    {
        public int Mise { get; set; }
        public Couleurs Couleur { get; set; }
    }

}
