using System;

namespace parcial1
{
    public class Program
    {
        static void Main(string[] args)
        {
            Gato oscar = new Gato("oscar");

            oscar.Dormir();
            oscar.Comer();
            oscar.HacerSonido();
        }
    }
}
