using System;

namespace Libreria2
{
    public class Biblioteca
    {
        // Array degli scaffali presenti nella biblioteca
        private Scaffale[] scf;
        private int numeroScaffali;
        // Contatore degli scaffali attualmente presenti
        private int contatoreScaffali = 0;
        private Prestito[] prestiti;
        private int numeroPrestiti;
        private int contatorePrestiti = 0;
        /// <summary>
        /// proprietà attributi
        /// </summary>
        public int numeroPrestitiProperty
        {
            get { return numeroPrestiti; }
            set { numeroPrestiti = value; }
        }
        public int numeroScaffaliProperty
        {
            get { return numeroScaffali; }
            set { numeroScaffali = value; }
        }
        public int contatoreScaffaliProperty
        {
            get { return contatoreScaffali; }
            set { contatoreScaffali = value; }
        }
        /// Costruttore della classe Biblioteca
        /// Inizializza la lista degli scaffali
        public Biblioteca(int numeroScaffali, int numeroPrestiti)
        {
            if (numeroScaffali <= 0)
            {
                Console.WriteLine("Numero scaffali non valido");
                this.numeroScaffali = 0;
                scf = new Scaffale[0];
            }
            else
            {
                this.numeroScaffali = numeroScaffali;
                scf = new Scaffale[numeroScaffali];
            }
            if (numeroPrestiti <= 0)
            {
                Console.WriteLine("numero di prestiti non valido");
            }
            else
            {
                this.numeroPrestiti = numeroPrestiti;
                prestiti = new Prestito[numeroPrestiti];
            }
        }

        /// Aggiunge uno scaffale alla biblioteca
        public void AggScf(Scaffale scaffale)
        {
            if (scaffale == null)
            {
                Console.WriteLine("Scaffale non valido");
                return;
            }
            if (contatoreScaffali >= numeroScaffali)
            {
                Console.WriteLine("Numero massimo di scaffali raggiunto, impossibile aggiungere altri scaffali.");
            }
            else
            {
                scf[contatoreScaffali] = scaffale;
                contatoreScaffali++;
            }
        }
        public void AggiungiPrestito(Prestito prestito)
        {
            prestiti[contatorePrestiti] = prestito;
            contatorePrestiti++;
        }
        public void RimuoviPrestito(int Id)
        {
            if (CercaPrestito(Id) == false)
            {
                Console.WriteLine("Non esiste il prestito inserito");
                return;
            }
            
            prestiti[Id] = null;
            Console.WriteLine("Prestito rimosso con successo");
        }
        public bool CercaPrestito(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine("Id non valido");
                return false;
            }
            for (int i = 0; i < contatorePrestiti; i++)
            {
                if (prestiti[i] != null && prestiti[i].idProperty == id)
                {
                    return true;
                }
            }
            return false;
        }

        /// Mostra tutti i libri presenti in ogni scaffale della biblioteca
        public void MstLib()
        {
            for (int i = 0; i < contatoreScaffali; i++)
            {
                if (scf[i] != null)
                {
                    scf[i].MstLb();
                }
            }
        }

        public void StampaScaffali()
        {
            for (int i = 0; i < contatoreScaffali; i++)
            {
                Console.WriteLine($"Scaffale {i + 1}:");
                if (scf[i] != null)
                {
                    scf[i].MstLb();
                }
                else
                {
                    Console.WriteLine("Scaffale vuoto.");
                }
                Console.WriteLine();
            }
        }
    }
}