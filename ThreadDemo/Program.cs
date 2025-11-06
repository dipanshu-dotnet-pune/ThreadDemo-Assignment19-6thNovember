using System;
using System.Threading;

class Program
{
    // AutoResetEvents to alternate turns
    static AutoResetEvent numberTurn = new AutoResetEvent(true);  // numbers start first
    static AutoResetEvent alphaTurn = new AutoResetEvent(false); // alphabets wait

    static void Main()
    {
        Console.WriteLine("Main Thread Started");

        Thread t1 = new Thread(() => PrintNumbers("Thread 1"));
        Thread t2 = new Thread(() => PrintAlphabets("Thread 2"));

        t1.Start();
        t2.Start();

        // Wait for both to finish
        t1.Join();
        t2.Join();

        Console.WriteLine("Main Thread Completed");
    }

    static void PrintNumbers(string label)
    {
        for (int i = 1; i <= 5; i++)
        {
            numberTurn.WaitOne(); // wait for our turn
            Console.WriteLine($"[{label}] Number: {i}");
            Thread.Sleep(150);     // simulate work
            alphaTurn.Set();       // hand over to alphabets
        }
    }

    static void PrintAlphabets(string label)
    {
        for (int i = 0; i < 5; i++)
        {
            alphaTurn.WaitOne(); // wait for our turn
            char ch = (char)('A' + i);
            Console.WriteLine($"[{label}] Alphabet: {ch}");
            Thread.Sleep(150);    // simulate work
            numberTurn.Set();     // hand over to numbers
        }
    }
}
