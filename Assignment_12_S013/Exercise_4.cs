using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_12_S013
{



    class Exercise_4
    {
        static void Main()
        {
            // 1. Create case-insensitive HashSet
            HashSet<string> emails =
                new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 2. Add emails
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            // 3. Print Count
            Console.WriteLine("Email Count: " + emails.Count);

            // 4. Create Set A and Set B
            HashSet<int> setA = new HashSet<int>
        {
            1, 2, 3, 4, 5
        };

            HashSet<int> setB = new HashSet<int>
        {
            4, 5, 6, 7, 8
        };

            // 5. UnionWith
            HashSet<int> unionSet = new HashSet<int>(setA);
            unionSet.UnionWith(setB);

            Console.WriteLine("\nUnion: " +
                              string.Join(", ", unionSet));

            // IntersectWith
            HashSet<int> intersectionSet = new HashSet<int>(setA);
            intersectionSet.IntersectWith(setB);

            Console.WriteLine("Intersection: " +
                              string.Join(", ", intersectionSet));

            // ExceptWith
            HashSet<int> differenceSet = new HashSet<int>(setA);
            differenceSet.ExceptWith(setB);

            Console.WriteLine("Difference: " +
                              string.Join(", ", differenceSet));

            // 6. IsSubsetOf
            HashSet<int> smallSet = new HashSet<int>
        {
            1, 2
        };

            Console.WriteLine("\nIs {1,2} Subset Of Set A: " +
                              smallSet.IsSubsetOf(setA));
        }
    }

}
