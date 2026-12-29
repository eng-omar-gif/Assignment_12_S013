using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_12_S013
{

    

    class Exercise_5
    {
        static void Main()
        {
            // Create printer queue
            Queue<string> printQueue = new Queue<string>();

            // Add 5 documents
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            // 1. Print queue contents and Count
            Console.WriteLine("Print Queue:");

            foreach (string document in printQueue)
            {
                Console.WriteLine(document);
            }

            Console.WriteLine("Count: " + printQueue.Count);

            // 2. Peek next document
            Console.WriteLine("\nNext Document: " + printQueue.Peek());

            // 3. Process the queue
            Console.WriteLine("\nPrinting Documents:");

            while (printQueue.Count > 0)
            {
                string document = printQueue.Dequeue();
                Console.WriteLine("Printing: " + document);
            }

            // 4. TryDequeue on empty queue
            bool success = printQueue.TryDequeue(out string nextDocument);

            Console.WriteLine("\nTryDequeue Succeeded: " + success);

            if (success)
            {
                Console.WriteLine("Document: " + nextDocument);
            }
            else
            {
                Console.WriteLine("Queue is Empty");
            }
        }
    }

}
