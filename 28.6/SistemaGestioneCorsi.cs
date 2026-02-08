using System;
using System.Collections.Generic;
using System.Text;

namespace _28._6
{
    public class SistemaGestioneCorsi
    {
        public List<Corso> Corsi { get; } = new List<Corso>();

        public void AggiungiCorso(Corso corso)
        {
            Corsi.Add(corso);
        }
    }
}