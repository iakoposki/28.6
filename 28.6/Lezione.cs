
using _28._6;
using System;
using System.Collections.Generic;
using System.Linq;

public class Lezione
{
    public DateTime Data { get; }
    public TimeSpan OrarioInizio { get; }
    public int Durata { get; }
    public Docente Docente { get; }
    public Aula Aula { get; }

    private List<Presenza> presenze = new List<Presenza>();

    public Lezione(DateTime data, TimeSpan orarioInizio, int durata, Docente docente, Aula aula)

    {
        Data = data;
        OrarioInizio = orarioInizio;
        Durata = durata;
        Docente = docente;
        Aula = aula;
    }

    public void RegistraPresenza(Studente studente, bool presente)
    {
        presenze.Add(new Presenza(studente, presente));
    }

    public List<Studente> Presenti()
    {
        return presenze
            .Where(p => p.Presente)
            .Select(p => p.Studente)
            .ToList();
    }

    public double MediaPresenti()
    {
        if (presenze.Count == 0) return 0;
        return presenze.Count(p => p.Presente);
    }
}
