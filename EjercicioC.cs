using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercitacion1_CatalinaBaviello
{
    internal class EjercicioC
    {
        //SECCION C-Pregunta 1
        //su error es que le falta un override ya que es una funcion heredada
        /*abstract class Forma
         {
           public abstract double Calcular();
         }

            class Rectangulo : Forma
         {
          public double Ancho { get; private set; }
          public double Alto { get; private set; }

          public Rectangulo(double ancho, double alto)
         {
           Ancho = ancho;
           Alto = alto;
         }

          public override double Calcular()
          {
            return Ancho * Alto;
          }
          }*/
        //SECCION C-Pregunta 2
        //Lo que esta mal es que Saldo es un metodo privado no se puede llamar 
        /*
         class CuentaBancaria 
     { 
     public decimal saldo; 
     public CuentaBancaria(decimal saldoInicial) 
     { 
         saldo = saldoInicial; 
     } 
     public decimal ObtenerSaldo() { return saldo; } 
     } 
     class CuentaCorriente : CuentaBancaria 
     { 
     public CuentaCorriente(decimal saldoInicial) : base(saldoInicial) {} 
     public void Depositar(decimal monto) 
     { 
         saldo = saldo + monto;   // ← algo está mal acá 
     } 
     } 
     */
        //SECCION C -Pregunta 3
        //El error es que esta llamando a la interfaz de IGuardable pero no implementa todos sus metodos.
        /* 
         interface IGuardable 
     { 
      void Guardar(); 
      void Cargar(); 
      bool EstaGuardado(); 
        class Documento : IGuardable
    {
    public string Titulo { get; private set; }

    public Documento(string titulo)
    {
        Titulo = titulo;
    }

    public void Guardar()
    {
        Console.WriteLine(Titulo + " guardado.");
    }

    public void Cargar()
    {
        Console.WriteLine("Cargando " + Titulo);
    }

    public bool EstaGuardado()
    {
        return true;
     }
    }
   }
      */
        
    }
}
