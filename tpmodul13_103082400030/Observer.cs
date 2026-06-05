using System;
using System.Collections.Generic;

namespace tpmodul113_103082400030
{
    public interface IObserver
    {
        void Update(string message);
    }

    public class Subject
    {
        private List<IObserver> observers = new List<IObserver>();
        private string state;

        public string State
        {
            get { return state; }
            set
            {
                state = value;
                Notify();
            }
        }

        public void Attach(IObserver observer)
        {
            Console.WriteLine("Observer ditambahkan.");
            observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            Console.WriteLine("Observer dihapus.");
            observers.Remove(observer);
        }

        public void Notify()
        {
            Console.WriteLine("Mengirim notifikasi...");

            foreach (IObserver observer in observers)
            {
                observer.Update(state);
            }
        }
    }

    public class ConcreteObserver : IObserver
    {
        private string name;

        public ConcreteObserver(string name)
        {
            this.name = name;
        }

        public void Update(string message)
        {
            Console.WriteLine($"{name} menerima pesan: {message}");
        }
    }
}