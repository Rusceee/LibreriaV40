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
        /// <summary>
        /// proprietà attributi
        /// </summary>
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
        public Biblioteca(int numeroScaffali)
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