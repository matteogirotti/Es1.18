using System;
using System.Collections.Generic;
using System.Threading;

enum Bevanda
{
    Caffe,
    Cappuccino,
    LatteMacchiato
}
class Program
{
    static Queue<Bevanda> codaOrdinazioni = new Queue<Bevanda>();
    static object lockCoda = new object();
    static int ordinazioniTotali = 30;
    static int ordinazioniPreparate = 0;
    static void Cliente(object nomeCliente)
    {
        Random random = new Random();
        for (int i = 0; i < 10; i++)
        {
            Bevanda bevanda = (Bevanda)random.Next(0, 3);
            lock (lockCoda)
            {
                codaOrdinazioni.Enqueue(bevanda);
                Console.WriteLine(nomeCliente + " ordina: " + bevanda);
                Monitor.Pulse(lockCoda);
            }
            Thread.Sleep(500);
        }
    }
    static void Barista()
    {
        while (true)
        {
            Bevanda bevanda;
            lock (lockCoda)
            {
                while (codaOrdinazioni.Count == 0)
                {
                    if (ordinazioniPreparate >= ordinazioniTotali)
                    {
                        return;
                    }
                    Monitor.Wait(lockCoda);
                }
                bevanda = codaOrdinazioni.Dequeue();
            }
            Console.WriteLine("Barista prepara: " + bevanda);
            Thread.Sleep(800);
            ordinazioniPreparate++;
        }
    }
    static void Main(string[] args)
    {
        Thread cliente1 = new Thread(Cliente);
        Thread cliente2 = new Thread(Cliente);
        Thread cliente3 = new Thread(Cliente);
        Thread barista = new Thread(Barista);
        barista.Start();
        cliente1.Start("Cliente 1");
        cliente2.Start("Cliente 2");
        cliente3.Start("Cliente 3");
        cliente1.Join();
        cliente2.Join();
        cliente3.Join();
        lock (lockCoda)
        {
            Monitor.Pulse(lockCoda);
        }
        barista.Join();
        Console.WriteLine("Bar chiuso");
    }
}