using _28._6;
using System;
using System.Text;

class Program
{
    static void Main()
    {
        var sistema = new SistemaGestioneCorsi();

        var corso = new Corso("Programmazione", 1, "Corso base C#");
        sistema.AggiungiCorso(corso);

        var docente = new Docente("Mario", "Rossi", "Informatica");
        var aula = new Aula("Aula 1", 30);

        var studente1 = new Studente("S001", "Luca", "Bianchi");
        var studente2 = new Studente("S002", "Anna", "Verdi");

        corso.AggiungiStudente(studente1);
        corso.AggiungiStudente(studente2);

        var lezione = new Lezione(DateTime.Today, new TimeSpan(9, 0, 0), 120, docente, aula);
        corso.AggiungiLezione(lezione);

        lezione.RegistraPresenza(studente1, true);
        lezione.RegistraPresenza(studente2, false);

        Console.WriteLine("Presenti alla lezione:");  
        foreach (var s in lezione.Presenti())
            Console.WriteLine(s);

        Console.WriteLine($"Media presenti lezione: {lezione.MediaPresenti()}");
        Console.WriteLine($"Media corso: {corso.MediaPresenzeCorso()}");
    }
}