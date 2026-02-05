using System;
using System.Collections.Generic;
using System.IO;

namespace servisna_knjiga
{
    public static class Admin
    {
        static string fileName = "servis.txt";

       
        public static void SaveService(string zapis)
        {
            StreamWriter sw = new StreamWriter(fileName, true);
            sw.WriteLine(zapis);
            sw.Close();
        }

   
        public static List<Servis> LoadServices()
        {
            List<Servis> lista = new List<Servis>();

            if (File.Exists(fileName) == false)
            {
                return lista;
            }

            StreamReader sr = new StreamReader(fileName);
            string linija;

            while ((linija = sr.ReadLine()) != null)
            {
                Servis s = Servis.FromString(linija);
                lista.Add(s);
            }

            sr.Close();
            return lista;
        }


        public static List<string> GetAllAsStrings()
        {
            List<string> rezultat = new List<string>();
            List<Servis> servisi = LoadServices();

            foreach (Servis s in servisi)
            {
                rezultat.Add(s.ToString());
            }

            return rezultat;
        }

      
        public static List<string> SearchByClientOrDevice(string query)
        {
            List<string> rezultat = new List<string>();
            List<Servis> servisi = LoadServices();

            foreach (Servis s in servisi)
            {
                if (s.Klijent.ToLower().Contains(query.ToLower()) ||
                    s.Uredaj.ToLower().Contains(query.ToLower()))
                {
                    rezultat.Add(s.ToString());
                }
            }

            return rezultat;
        }

        
        public static List<string> GetCountByStatus()
        {
            List<string> rezultat = new List<string>();
            List<Servis> servisi = LoadServices();

            Dictionary<string, int> brojac = new Dictionary<string, int>();

            foreach (Servis s in servisi)
            {
                if (brojac.ContainsKey(s.Status))
                {
                    brojac[s.Status]++;
                }
                else
                {
                    brojac.Add(s.Status, 1);
                }
            }

            foreach (string status in brojac.Keys)
            {
                rezultat.Add(status + ": " + brojac[status]);
            }

            return rezultat;
        }
    }
}