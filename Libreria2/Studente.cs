using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Libreria2
{
    public class Studente()
    {
        /// <summary>
        /// dichiarazione attributi
        /// </summary>
        private string nome;
        private string cognome;
        private int eta;
        private string indirizzo;
        /// <summary>
        /// proprietà attributi
        /// </summary>
        public string nomeProperty
        {
            get { return nome; }
            set { nome = value; }
        }
        public string cognomeProperty
        {
            get { return cognome; }
            set { cognome = value; }
        }
        public int etaProperty
        {
            get { return eta; }
            set { eta = value; }
        }
        public string indirizzoProperty
        {
            get { return indirizzo; }
            set { indirizzo = value; }
        }
        /// <summary>
        /// costruttore
        /// </summary>
        /// <param name="nome"></param>
        /// <param name="cognome"></param>
        /// <param name="eta"></param>
        /// <param name="indirizzo"></param>
           
        public Studente(string nome, string cognome, int eta, string indirizzo)
        {
            if (nome == null || nome == "")
            {
                Console.WriteLine("Nome non valido");

            }
            else
            {
                this.nome = nome;
            }
            if (cognome == null || cognome == "")
            {
                Console.WriteLine("Cognome non valido");

            }
            else
            {
                this.cognome = cognome;
            }
            if (eta < 0)
            {
                Console.WriteLine("Eta non valida");
                this.eta = 0;
            }
            else
            {
                this.eta = eta;
            }
            if (indirizzo == null || indirizzo == "")
            {
                Console.WriteLine("Indirizzo non valido");

            }
            else
            {
                this.indirizzo = indirizzo;
            }

        }
    }
}
