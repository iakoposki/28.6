using System;
using System.Collections.Generic;
using System.Text;

namespace _28._6
{
    public class Docente
    {
        public string Nome { get; }
        public string Cognome { get; }
        public string TitoloStudio { get; }

        public Docente(string nome, string cognome, string titoloStudio)
        {
            Nome = nome;
            Cognome = cognome;
            TitoloStudio = titoloStudio;
        }

        public override string ToString()
        {
            return $"{Nome} {Cognome} ({TitoloStudio})";
        }
    }
}