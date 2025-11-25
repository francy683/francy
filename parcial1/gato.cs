using System;

namespace parcial1
{
    public class Gato : Animal, IAnimalActions
    {
        public Gato(string nombre) : base(nombre)
        {
        }

        public void Dormir()
        {
            Console.WriteLine($"{Nombre} esta dormido");
        }
        
        public void Comer()
        {
            Console.WriteLine($"{Nombre} esta comiendo");
        }


        public void HacerSonido()
        {
            Console.WriteLine($"{Nombre} hace Miau!!!");
        }
    }
}
