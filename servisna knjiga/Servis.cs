using System;

namespace servisna_knjiga
{
    public class Servis
    {
        public string Klijent;
        public string Uredaj;
        public string Kvar;
        public string Datum;
        public string Status;
        public bool Garantni;

        public static Servis FromString(string linija)
        {
            string[] dijelovi = linija.Split('|');

            Servis s = new Servis();
            s.Klijent = dijelovi[0];
            s.Uredaj = dijelovi[1];
            s.Kvar = dijelovi[2];
            s.Datum = dijelovi[3];
            s.Status = dijelovi[4];

            if (dijelovi[5] == "Da")
                s.Garantni = true;
            else
                s.Garantni = false;

            return s;
        }

  
        public override string ToString()
        {
            string g;

            if (Garantni)
                g = "Da";
            else
                g = "Ne";

            return Klijent + " | " + Uredaj + " | " + Kvar + " | " +
                   Datum + " | " + Status + " | Garantni: " + g;
        }
    }
}