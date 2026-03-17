using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Inlämningsuppgift1Adressbok.Classes
{
    public class Adress
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Street { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }


        // Text som visas i listboxen
        public override string ToString()
        {
            return $"{FirstName} {LastName}, {Street}, {PostalCode} {City}, Tel: {PhoneNumber}, Email: {Email}";
        }

        // Text som sparas i filen
        public string ToFileString()
        {
            return $"{FirstName};{LastName};{Street};{PostalCode};{City};{PhoneNumber};{Email}";
        }

        // Skapar ett Adress-objekt från en rad i textfilen
        public static Adress FromFileString(string line)
        {
            string[] parts = line.Split(';');
            Adress adress = new Adress();

            adress.FirstName = parts[0];
            adress.LastName = parts[1];
            adress.Street = parts[2];
            adress.PostalCode = parts[3];
            adress.City = parts[4];
            adress.PhoneNumber = parts[5];
            adress.Email = parts[6];

            return adress;
        }
    }
}
