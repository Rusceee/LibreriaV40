using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria2
{
    public class Libro
    {
        private string titolo;
        public string titoloProperty
        {
            get { return titolo; }
            set { titolo = value; }
        }

        public Libro(string titolo)
        {
            if (string.IsNullOrEmpty(titolo))
            {
                Console.WriteLine("Titolo non valido");
                this.titolo = "";
            }
            else
            {
                this.titolo = titolo;
            }
        }

        public string GetTitolo()
        {
            return titolo;
        }
    }
}
