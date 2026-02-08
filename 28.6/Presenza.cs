using System;
using System.Collections.Generic;
using System.Text;

namespace _28._6
{
    public class Presenza
    {
        public Studente Studente { get; }
        public bool Presente { get; set; }

        public Presenza(Studente studente, bool presente)
        {
            Studente = studente;
            Presente = presente;
        }
    }
}