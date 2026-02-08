using System;
using System.Collections.Generic;
using System.Text;


namespace _28._6
{


    public class Aula
    {
        public string Nome { get; }
        public int Capienza { get; }
        public List<string> Risorse { get; }

        public Aula(string nome, int capienza)
        {
            Nome = nome;
            Capienza = capienza;
            Risorse = new List<string>();
        }
    }
}
