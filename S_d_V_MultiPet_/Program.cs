using System;
using System.Collections.Generic;

namespace MultiPet
{
    class Mascota
    {
        private string _nombre;

        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        public virtual void HacerSonido()
        {
            Console.WriteLine("La mascota hace un sonido.");
        }
    }

    class Perro : Mascota
    {
        public override void HacerSonido()
        {
            Console.WriteLine(Nombre + " dice: ¡Guau!");
        }
    }

    class Gato : Mascota
    {
        public override void HacerSonido()
        {
            Console.WriteLine(Nombre + " dice: ¡Miau!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Mascota> mascotas = new List<Mascota>();

            Perro perro = new Perro();
            perro.Nombre = "Firulais";

            Gato gato = new Gato();
            gato.Nombre = "Michi";

            mascotas.Add(perro);
            mascotas.Add(gato);

            foreach (Mascota mascota in mascotas)
            {
                mascota.HacerSonido();
            }

            Console.ReadKey();
        }
    }
}