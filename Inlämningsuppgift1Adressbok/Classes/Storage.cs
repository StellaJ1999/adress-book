using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inlämningsuppgift1Adressbok.Classes
{
    // Hanterar lagring och hämtning av adresser från en textfil
    public class Storage
    {

        private static string filePath = @"C:\Users\stell\Desktop\Nackademin\Programmering i C#\Textfiler\Adressbok.txt";

        public static List<Adress> Load() 
        {
            List<Adress> addresses = new List<Adress>();
            if (!File.Exists(filePath))
            {
                return addresses; // Returnera en tom lista om filen inte finns
            }

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line; // Läs filen rad för rad
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue; // Hoppa över tomma rader

                    Adress adress = Adress.FromFileString(line);
                    addresses.Add(adress); // Lägg till adressen i listan
                }
            }

            return addresses; // Returnera listan med adresser
        }

        // Sparar listan med adresser till fil

        public static void Save(List<Adress> addresses) 
        {
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                foreach (Adress adress in addresses)
                {
                    writer.WriteLine(adress.ToFileString()); // Skriv varje adress till filen
                }
            }
        }
    }
}
