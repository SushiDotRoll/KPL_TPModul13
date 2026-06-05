using System;

namespace tpmodul113_103082400030
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject();

            ConcreteObserver observerA =
                new ConcreteObserver("Observer A");

            ConcreteObserver observerB =
                new ConcreteObserver("Observer B");

            subject.Attach(observerA);
            subject.Attach(observerB);

            Console.WriteLine("\nPerubahan State Pertama");
            subject.State = "Data baru tersedia";

            Console.WriteLine();

            subject.Detach(observerA);

            Console.WriteLine("\nPerubahan State Kedua");
            subject.State = "Data telah diperbarui";

            Console.ReadKey();
        }
    }
}