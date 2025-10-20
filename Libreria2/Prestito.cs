using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria2
{
    public class Prestito
    {
        /// <summary>
        /// attriti
        /// </summary>
        private int id;
        private Studente studente;
        private Libro libro;
        // private DateTime dataInizio;
        /// <summary>
        /// priprietà attributi
        /// </summary>
        public int idProperty
        {
            get { return id; }
            set { id = value; }
        }
        public Studente studenteProperty
        {
            get { return studente; }
            set { studente = value; }
        }
        public Libro libroProperty
        {
            get { return libro; }
            set { libro = value; }
        }
        /* 
            public DateTime dataInizioProperty
        {
            get { return dataInizio; }
            set { dataInizio = value; }
        }  
        */

        /// <summary>
        /// costruttore della classe Prestito
        /// </summary>
        /// <param name="studente"></param>
        /// <param name="libro"></param>
        /// <param name="dataInizio"></param>
        /// <param name="dataFine"></param>
        public Prestito(Studente studente, Libro libro, /* DateTime dataInizio , */int id)
        {
            //controlli sui parametri
            if (studente == null)
            {
                Console.WriteLine("Studente non valido");
                this.studente = new Studente();
            }
            else
            {
                this.studente = studente;
            }
            if (libro == null)
            {
                Console.WriteLine("Libro non valido");
                
            }
            else
            {
                this.libro = libro;
            }
            if(dataInizio > DateTime.Now)
            {
                Console.WriteLine("Data inizio non valida");
               
            }
           /* else
            {
                this.dataInizio = dataInizio;
            }
            if(id <= 0)
            {
                Console.WriteLine("ID non valido");
            }
            else
            {
                this.id = id;
            }

            */


        }
    }
}
