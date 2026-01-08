using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LudzieEdycja
{
    public class Osoba
    {
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public string DataUr { get; set; }
        public bool Student { get; set; }
        public double Wzrost { get; set; }
        //pusty konstruktor (tworzy osobę bez podawania jej danych
        public Osoba() { }
        
        public Osoba(string imie, string nazwisko, string dataUr, bool student, double wzrost)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            DataUr = dataUr;
            Student = student;
            Wzrost = wzrost;
        }
    }
}
