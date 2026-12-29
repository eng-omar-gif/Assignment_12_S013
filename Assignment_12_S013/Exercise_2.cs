using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_12_S013
{



    class Exercise_2
    {
        static void Main()
        {
            // 1. Create leaderboard
            SortedDictionary<int, string> leaderboard =
                new SortedDictionary<int, string>();

            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            // 2. Print all entries
            Console.WriteLine("Leaderboard:");

            foreach (var player in leaderboard)
            {
                Console.WriteLine(player.Key + " = " + player.Value);
            }

            // 3. Access first key and first value
            Console.WriteLine("\nFirst Score: " + leaderboard.First().Key);
            Console.WriteLine("First Player: " + leaderboard.First().Value);

            // 4. Check if score 500 exists
            Console.WriteLine("\nScore 500 Exists: " +
                              leaderboard.ContainsKey(500));

            // 5. Safely get player with score 999
            if (leaderboard.TryGetValue(999, out string playerName))
            {
                Console.WriteLine("Player: " + playerName);
            }
            else
            {
                Console.WriteLine("Score 999 Not Found");
            }

            // 6. Remove player with score 200
            leaderboard.Remove(200);

            Console.WriteLine("\nUpdated Leaderboard:");

            foreach (var player in leaderboard)
            {
                Console.WriteLine(player.Key + " = " + player.Value);
            }
        }
    }

}
