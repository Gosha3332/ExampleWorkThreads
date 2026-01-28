using System;
using System.Threading;
using System.Threading.Tasks;

namespace WorkTreads
{
    internal class Program
    {
        private static CountdownEvent countdown = new CountdownEvent(3);
        static void Main(string[] args)
        {
            #region example1

            Parallel.For(1, 5, (int i) => { Console.WriteLine($"{i}, sum = {i + i}, id = {Task.CurrentId}"); });

            #endregion

            #region example2

            Parallel.Invoke(
               () =>
               {
                   Task.Delay(1000).Wait();
                   Console.WriteLine("end1");
               },
               () =>
               {
                   Task.Delay(1).Wait();
                   Console.WriteLine("end2");
               },
               () =>
               {
                   Task.Delay(500).Wait();
                   Console.WriteLine("end3");
               }
            );

            #endregion

            #region example3

            Task task1 = new Task(() => { Console.WriteLine("end1"); });
            Task task2 = new Task(() =>
            {
                Thread.Sleep(2000);
                Console.WriteLine("end2");
            });
            Task task3 = new Task(() => { Console.WriteLine("end3"); });

            task1.Start();
            task2.Start();
            task3.Start();

            #endregion

            #region example4

            Task t1 = new Task(() => 
            { 
                Console.WriteLine("end1.2");
                countdown.Signal();
            });
            Task t2 = new Task(() =>
            {
                Console.WriteLine("end2.2");
                countdown.Signal();
            });
            Task t3 = new Task(() => 
            { 
                Console.WriteLine("end3.2");
                Thread.Sleep(6000);
                countdown.Signal();
            });

            t1.Start();
            t2.Start();
            t3.Start();

            countdown.Wait();
            Console.WriteLine("end operation");

            #endregion

            Console.ReadKey();
        }
    }

}
