using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercitacion1_CatalinaBaviello
{
    internal class EjercicioE
    {
              
        
public interface IVacunable
    {
        bool EstaVacunado { get; }
        void Vacunar(string vacuna);
    }

    public interface IEntrenable
    {
        string NivelEntrenamiento { get; }
        void Entrenar(string ejercicio);
    }

    public abstract class Animal
    {
        public string Nombre { get; }
        public string Especie { get; }

        protected Animal(string nombre, string especie)
        {
            Nombre = nombre;
            Especie = especie;
        }

        public abstract void Hablar();

        public virtual void Descripcion()
        {
            Console.WriteLine($"Soy {Nombre}, un/a {Especie}.");
        }
    }

    

    public class Perro : Animal, IVacunable, IEntrenable
    {
        public bool EstaVacunado { get; private set; }
        public string NivelEntrenamiento { get; private set; } = "Sin entrenar";

        public Perro(string nombre) : base(nombre, "Perro") { }

        public override void Hablar() =>
            Console.WriteLine($"{Nombre} dice: ¡Guau!");

        public void Vacunar(string vacuna)
        {
            EstaVacunado = true;
            Console.WriteLine($"{Nombre} fue vacunado con: {vacuna}.");
        }

        public void Entrenar(string ejercicio)
        {
            NivelEntrenamiento = ejercicio;
            Console.WriteLine($"{Nombre} entrenó: {ejercicio}.");
        }

        public override void Descripcion()
        {
            base.Descripcion();
            Console.WriteLine($"  Vacunado: {EstaVacunado} | Nivel: {NivelEntrenamiento}");
        }
    }

    

    public class Gato : Animal, IVacunable
    {
        public bool EstaVacunado { get; private set; }

        public Gato(string nombre) : base(nombre, "Gato") { }

        public override void Hablar() =>
            Console.WriteLine($"{Nombre} dice: ¡Miau!");

        public void Vacunar(string vacuna)
        {
            EstaVacunado = true;
            Console.WriteLine($"{Nombre} fue vacunado con: {vacuna}.");
        }

        public override void Descripcion()
        {
            base.Descripcion();
            Console.WriteLine($"  Vacunado: {EstaVacunado}");
        }
    }

    public class Veterinaria
    {
        private List<Animal> pacientes = new List<Animal>();

        public void AgregarAnimal(Animal a)
        {
            pacientes.Add(a);
            Console.WriteLine($"  >> {a.Nombre} registrado en la veterinaria.");
        }

        public void MostrarPacientes()
        {
            Console.WriteLine("PACIENTES");
            foreach (Animal a in pacientes)
                a.Descripcion();
            
        }

        public void VacunarTodos(string vacuna)
        {
            Console.WriteLine($"\n Vacunando con: {vacuna} ");
            foreach (Animal a in pacientes)
            {
                if (a is IVacunable v)
                    v.Vacunar(vacuna);
            }
        }
    }

   
    class Program
    {
        static void Main()
        {
            Veterinaria vet = new Veterinaria();

            Perro perro = new Perro("Rex");
            Gato gato = new Gato("Mishi");

            vet.AgregarAnimal(perro);
            vet.AgregarAnimal(gato);

            perro.Entrenar("Sentarse");

            vet.VacunarTodos("Rabia");
            vet.MostrarPacientes();
        }
    }
}
}