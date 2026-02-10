using System;
using System.Threading;
using System.Threading.Tasks;

namespace WorkTreads
{
    internal class Program
    {
        private static CountdownEvent countdown = new CountdownEvent(3);
        //массив сигналов(событий) выполнение которых ожидается программой
        static void Main(string[] args)
        {
            #region example1

            Parallel.For(1, 5, (int i) => { Console.WriteLine($"{i}, sum = {i + i}, id = {Task.CurrentId}"); });
            //Этот метод позволяет запускать цикл for, но при этом каждая отдельная итерация будет происходить параллельно со всеми на отдельном потоке процессора
            //При условии, что цикл параллельный, то и вывод будет отличатся
            //Стандартный цикл вывел бы результат всенх итераций поочередно: 12345
            //параллельный for будет выводит результат итераций вразнобой, т.к как вывод результата будет произведен как только опреация закончена и процессор может с разной скоростью вычислять итерацию
            #endregion

            #region example2

            Parallel.Invoke(
               () =>
               {
                   Task.Delay(1000).Wait();
                   //метод задержки потока на опредеенное время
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

            //Этот метод позволяет запускать одновременно несколько функций на разных потоках и вывод опять будет идти в разнобой, т.к вывод будут сразу после выполнения операции
            //И если первая функция будет выполнятся дольше второй, то она будет выведена после второй функции

            #endregion

            #region example3

            Task task1 = new Task(() => { Console.WriteLine("end1"); });
            Task task2 = new Task(() =>
            {
                Thread.Sleep(2000);
                //метод выключения потока на определенное время
                Console.WriteLine("end2");
            });
            Task task3 = new Task(() => { Console.WriteLine("end3"); });

            task1.Start();
            task2.Start();
            task3.Start();

            //Потоки можно выоделять в объект таск и выполнять задачу в нужный момент

            #endregion

            #region example4

            Task t1 = new Task(() => 
            { 
                Console.WriteLine("end1.2");
                countdown.Signal();
                //Команда выполнения события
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
            //Команда ожидания выполнения всех событий
            Console.WriteLine("end operation");

            //Также, при наличие определенный задач, который обязательно должны выполнится на момент выполнения другой части программы, то можно поставить ожидание выполнения этих задач
            //Для этого выделяется массив "сигналов", и в нужном месте ставится выполнения метода ожидания сигналов, без которых программа не пойдет дальше
            #endregion

            Console.ReadKey();
        }
    }

}
