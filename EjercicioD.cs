using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercitacion1_CatalinaBaviello
{
    internal class EjercicioD
    {
        //SECCION D-Pregunta 1 
        /*
         { 
          public string Nombre { get___; set___; } 
          public int    Edad   { get___; set___; } 
 
          public Persona(string nombre, int edad) 
         { 
        Nombre = nombre; 
        Edad   = edad; 
        } 
 
         public virtual___ void Saludar() 
       { 
        Console.WriteLine("Hola, soy " + Nombre + ", tengo " + Edad + " 
          años."); 
         } 
         }   
 
       public class Estudiante : Persona 
          { 
        public string Carrera { get; set___; } 
 
       public Estudiante(string nombre, int edad, string carrera) 
        :base___ (nombre, edad) 
        {  
        Carrera = carrera; 
        } 
 
         public override ___ void Saludar() 
        { 
        Console.WriteLine("Soy " + Nombre + ", estudiante de " + Carrera + "."); 
        } 
      } 
      */
        //SECCION D - Pregunta 2
        /*
         public class___ ICalculable 
        { 
           double ___ Calcular(); 
            string Descripcion(); 
         }  
 
            public class Circulo :___ ICalculable 
     { 
       public double Radio { get; private set; } 
       public Circulo(double radio) 
        { Radio = radio; }
        public override___ double Calcular() 
       { 
            return 3.14 * Radio * Radio; 
       } 
          public override___ string Descripcion() 
       { 
        return "Circulo de radio " + Radio; 
       } 
       } 
          // En Program.cs: 
      ICalculable figura = New___ Circulo(5); 
      Console.WriteLine(figura.Descripcion() + "  Area: " + figura.Calcular());
         */
    }
}

















