using _28._6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class Corso
{
    public string Nome { get; }
    public int Edizione { get; }
    public string Descrizione { get; }

    public List<Lezione> Lezioni { get; } = new List<Lezione>();
    public List<Studente> Studenti { get; } = new List<Studente>();

    public Corso(string nome, int edizione, string descrizione)
    {
        Nome = nome;
        Edizione = edizione;
        Descrizione = descrizione;
    }

    public void AggiungiStudente(Studente studente)
    {
        Studenti.Add(studente);
    }

    public void AggiungiLezione(Lezione lezione)
    {
        Lezioni.Add(lezione);
    }

    public double MediaPresenzeCorso()
    {
        if (Lezioni.Count == 0) return 0;
        return Lezioni.Average(l => l.MediaPresenti());
    }
}
