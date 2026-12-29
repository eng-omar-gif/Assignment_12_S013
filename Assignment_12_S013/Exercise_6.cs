using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_12_S013
{



    class Exercise_6
    {
        static void Main()
        {
            // Create browser history
            Stack<string> browserHistory = new Stack<string>();

            // 1. Push 5 URLs
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");

            // 2. Peek current page
            Console.WriteLine("Current Page: " + browserHistory.Peek());

            // 3. Press Back 3 times
            Console.WriteLine("\nGoing Back:");

            for (int i = 0; i < 3; i++)
            {
                string leavingPage = browserHistory.Pop();

                Console.WriteLine("Leaving: " + leavingPage);
            }

            // 4. Print current page
            if (browserHistory.Count > 0)
            {
                Console.WriteLine("\nCurrent Page After Back: " +
                                  browserHistory.Peek());
            }

            // 5. TryPop on empty stack
            while (browserHistory.Count > 0)
            {
                browserHistory.Pop();
            }

            bool success = browserHistory.TryPop(out string page);

            Console.WriteLine("\nTryPop Succeeded: " + success);

            if (success)
            {
                Console.WriteLine("Page: " + page);
            }
            else
            {
                Console.WriteLine("Stack is Empty");
            }
        }
    }

}
