using Libreria2;
using System;

public class Scaffale
{
    private string codice;
    private Libro[] libri; // Array di libri presenti nello scaffale
    private int count;     // Numero di libri attualmente presenti

    // Costruttore
    public Scaffale(string codice)
    {
        this.codice = codice;
        libri = new Libro[10];
        count = 0;
    }

    //proprietà attributi
    public string codiceProperty
    {
        get { return codice; }
        set { codice = value; }
    }
    public int countProperty
    {
        get { return count; }
        set { count = value; }
    }

    public Scaffale(string codice, int maxLibri)
    {
        this.codice = codice;
        libri = new Libro[maxLibri];
        count = 0;
    }

    // Aggiunge un libro in una posizione specifica dello scaffale
    public void AggiungiLibroPosizione(Libro libro, int posizione)
    {
        if (posizione >= 0 && posizione < libri.Length)
        {
            if (libri[posizione] == null)
            {
                libri[posizione] = libro;
                count++;
            }
            else
            {
                Console.WriteLine("Posizione già occupata.");
            }
        }
        else
        {
            Console.WriteLine("Posizione non valida.");
        }
    }

    // Verifica se un libro è presente nello scaffale
    public bool LibroPresente(Libro libro)
    {
        for (int i = 0; i < count; i++)
        {
            if (libri[i] == libro)
            {
                Console.WriteLine("Il libro è presente nello scaffale.");
                return true;
            }
        }
        Console.WriteLine("Il libro non è presente nello scaffale.");
        return false;
    }

    //Trova la posizione del libro
    public int TrovaLibro(Libro libro)
    {
        if (LibroPresente(libro) == true)
        {
            for (int i = 0; i < count; i++)
            {
                if (libri[i] == libro)
                {
                    Console.WriteLine("Il libro è alla posizione :" + i);
                    return i;
                }
            }
            return -1;
        }
        else
        {
            Console.WriteLine("Il libro non è presente nello scaffale.");
            return -1;
        }
    }

    // Rimuove un libro da una posizione specifica dello scaffale
    public void RimuoviLibroPosizione(int posizione)
    {
        if (posizione >= 0 && posizione < libri.Length)
        {
            if (libri[posizione] != null)
            {
                libri[posizione] = null;
                count--;
            }
            else
            {
                Console.WriteLine("Nessun libro in questa posizione.");
            }
        }
        else
        {
            Console.WriteLine("Posizione non valida.");
        }
    }

    // Rimuove un libro dallo scaffale
    public void RimuoviLibro(Libro libro)
    {
        for (int i = 0; i < count; i++)
        {
            if (libri[i] == libro)
            {
                libri[i] = null;
                // Sposta i libri successivi indietro
                for (int j = i; j < count - 1; j++)
                {
                    libri[j] = libri[j + 1];
                }
                libri[count - 1] = null;
                count--;
                break;
            }
        }
    }

    // Aggiunge un libro allo scaffale
    public void AggiungiLibro(Libro libro)
    {
        if (count >= libri.Length)
        {
            Console.WriteLine("Scaffale pieno.");
           
        }
        else
        {
            libri[count] = libro;
            count++;
        }
            
    }

    public void AggLb(Libro libro)
    {
        AggiungiLibro(libro);
    }

    public void MstLb()
    {
        MostraLibri();  
    }

    // Mostra tutti i libri presenti nello scaffale
    public void MostraLibri()
    {
        Console.WriteLine($"Scaffale {codice}");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(libri[i].GetTitolo());
        }
    }
}