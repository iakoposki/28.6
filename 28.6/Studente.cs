using System;
using System.Collections.Generic;
using System.Text;

namespace _28._6
{
    public class Studente
    {
        public string Matricola { get; }
        public string Nome { get; }
        public string Cognome { get; }

        public Studente(string matricola, string nome, string cognome)
        {
            Matricola = matricola;
            Nome = nome;
            Cognome = cognome;
        }

        public override string ToString()
        {
            return $"{Matricola} - {Nome} {Cognome}";
        }
    }
}
