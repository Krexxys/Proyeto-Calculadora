using System;
using System.Collections.Generic;

namespace CalculadoraMVC.Models
{
    public class Calculadora
    {
        // Propiedades exactas del diagrama UML
        public double Numero1 { get; set; }
        public double Numero2 { get; set; }

        // Propiedades auxiliares para la interfaz y estado
        public string Operacion { get; set; } = "Sumar";
        public double? Resultado { get; set; }
        public string? MensajeError { get; set; }
        public List<string> Historial { get; set; } = new List<string>();

        // Métodos exactos del diagrama UML
        public double Sumar()
        {
            return Numero1 + Numero2;
        }

        public double Restar()
        {
            return Numero1 - Numero2;
        }

        public double Multiplicar()
        {
            return Numero1 * Numero2;
        }

        public double Dividir()
        {
            if (Numero2 == 0)
            {
                throw new DivideByZeroException("No se puede dividir entre cero.");
            }
            return Numero1 / Numero2;
        }
    }
}