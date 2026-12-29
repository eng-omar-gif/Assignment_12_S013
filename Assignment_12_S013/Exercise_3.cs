using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_12_S013
{


    class Exercise_3
    {
        static void Main()
        {
            // 1. Create phone book with 4 contacts
            Dictionary<string, string> phoneBook = new Dictionary<string, string>();

            phoneBook.Add("Ahmed", "01011111111");
            phoneBook.Add("Sara", "01022222222");
            phoneBook.Add("Ali", "01033333333");
            phoneBook.Add("Mona", "01044444444");

            // 2. Add or update using [] syntax
            phoneBook["Ahmed"] = "01099999999";

            // 3. Try adding duplicate using Add()
            try
            {
                phoneBook.Add("Ahmed", "01055555555");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Add Error: " + ex.Message);
            }

            // 4. Try adding duplicate using TryAdd()
            bool added = phoneBook.TryAdd("Ahmed", "01066666666");

            Console.WriteLine("TryAdd Succeeded: " + added);

            // 5. Search for a contact that doesn't exist
            bool exists = phoneBook.ContainsKey("Omar");

            Console.WriteLine("Omar Exists: " + exists);

            // 6. Get contact with fallback
            string phone = phoneBook.GetValueOrDefault("Omar", "Not Found");

            Console.WriteLine("Omar Phone: " + phone);

            // 7. Print all Keys on one line
            Console.WriteLine("\nNames: " + string.Join(", ", phoneBook.Keys));

            // Print all Values on another line
            Console.WriteLine("Phone Numbers: " + string.Join(", ", phoneBook.Values));
        }
    }

}
