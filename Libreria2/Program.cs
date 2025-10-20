using System;

namespace Libreria2;
class Program
{
    static void Main(string[] args)
    {
        // Crea una nuova biblioteca con 10 scaffali
        Biblioteca bib1 = new Biblioteca(10, 10);
        // Crea uno scaffale con codice "1" e massimo 10 libri
        Scaffale scaf1 = new Scaffale("1", 10);
        // Aggiunge un libro allo scaffale
        scaf1.AggLb(new Libro("Libro 1"));
        // Aggiunge lo scaffale alla biblioteca
        bib1.AggScf(scaf1);
        // Mostra i libri presenti nella biblioteca
        bib1.MstLib();
        Console.WriteLine();

        // Crea una seconda biblioteca con 10 scaffali
        Biblioteca bib2 = new Biblioteca(10, 10);
        // Crea uno scaffale con codice "1" e massimo 10 libri
        Scaffale scaf2 = new Scaffale("1", 10);
        // Aggiunge 10 libri allo scaffale
        for (int i = 1; i <= 10; i++)
        {
            scaf2.AggLb(new Libro("Libro " + i));
        }
        // Aggiunge lo scaffale alla biblioteca
        bib2.AggScf(scaf2);
        // Mostra i libri presenti nella biblioteca
        bib2.MstLib();
        Console.WriteLine();

        // Crea una terza biblioteca con 10 scaffali
        Biblioteca bib3 = new Biblioteca(10,10);

        // Contatore per i titoli dei libri
        int contatoreLibro = 10;

        // Crea 5 scaffali, ognuno con 2 libri
        for (int i = 1; i <= 5; i++)
        {
            Scaffale scaffale3 = new Scaffale(i.ToString(), 2);
            for (int j = 0; j < 2; j++)
            {
                scaffale3.AggLb(new Libro("Libro " + contatoreLibro));
                contatoreLibro++;
            }
            bib3.AggScf(scaffale3);
        }
        // Mostra i libri presenti nella biblioteca
        bib3.MstLib();

        // Test Biblioteca con prestiti
        Biblioteca bib = new Biblioteca(3, 5);

        // Test Scaffale e Libro
        Scaffale scaf = new Scaffale("A", 3);
        Libro lib1 = new Libro("Il Signore degli Anelli");
        Libro lib2 = new Libro("1984");
        Libro lib3 = new Libro("Il piccolo principe");

        // Aggiungi libri
        scaf.AggLb(lib1);
        scaf.AggLb(lib2);
        scaf.AggLb(lib3);

        // Mostra libri
        scaf.MstLb();

        // Trova libro
        int pos = scaf.TrovaLibro(lib2);
        Console.WriteLine($"Posizione di '1984': {pos}");

        // Rimuovi libro
        scaf.RimuoviLibro(lib2);
        scaf.MstLb();

        // Aggiungi libro in posizione
        scaf.RimuoviLibroPosizione(1);
        scaf.AggiungiLibroPosizione(new Libro("Harry Potter"), 1);
        scaf.MstLb();

        // Verifica presenza libro
        bool presente = scaf.LibroPresente(lib1);
        Console.WriteLine($"Il libro 'Il Signore degli Anelli' è presente? {presente}");

        // Test proprietà
        Console.WriteLine($"Codice scaffale: {scaf.codiceProperty}");
        Console.WriteLine($"Numero libri: {scaf.countProperty}");

        // Aggiungi scaffale a biblioteca
        bib.AggScf(scaf);

        // Mostra libri in biblioteca
        bib.MstLib();
        /* 
        private string nome;
        private string cognome;
        private int eta;
        private string indirizzo;
        */
        // Test prestiti
        Studente stud1 = new Studente("David", "Veneti", 31, "Via David Veneti 69");
        Studente stud2 = new Studente("Luca", "Pulga", 22, "Via Luca Pulga 69");
        Prestito p1 = new Prestito(stud1,lib1,0);
        Prestito p2 = new Prestito(stud2,lib2,1);

        bib.AggiungiPrestito(p1);
        bib.AggiungiPrestito(p2);

        // Cerca prestito
        Console.WriteLine(bib.CercaPrestito(1));
        Console.WriteLine(bib.CercaPrestito(3));

        // Rimuovi prestito
        bib.RimuoviPrestito(1);
        Console.WriteLine(bib.CercaPrestito(2));

        // Stampa scaffali
        bib.StampaScaffali();
    }
}