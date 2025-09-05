using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4JLSC_JhonatanGuizar_04cs
{
    //se define clase abtracta que se define clase Cuadrilatero Triangulo Circulo
    abstract class Figurageometrica
    {
        public abstract string Descripcion();
        public abstract double Area();


    }
    //Clase como Cuadrilatero son clases hijas de la clase Figurageometrica
    class Cuadrilatero : Figurageometrica
    {
        private double baseCuadrilatero;
        private double altura;
        public Cuadrilatero(double baseCuadrilatero, double altura)
        {
            this.baseCuadrilatero = baseCuadrilatero;
            this.altura = altura;
        }
        public override string Descripcion()
        {
            //if condicional de comparacion de altura con base para declarar si es cuadrado o rectangulo
            return "figura geometrica Cuadrilatero";
        }
        public override double Area()
        {
            return baseCuadrilatero * altura;
        }
    }
    class Triangulo : Figurageometrica

    {
        private double baseTriangulo;
        private double altura;
        public Triangulo(double baseTriangulo, double altura)
        {
            this.baseTriangulo = baseTriangulo;
            this.altura = altura;
        }
        public override string Descripcion()
        {
            return "figura geometrica Triangulo";
        }
        public override double Area()
        {
            return ((baseTriangulo * altura) / 2);
        }
    }

    class Circulo : Figurageometrica
    {
        private double radio;
        public Circulo(double radio)
        {
            this.radio = radio;

        }

        public override string Descripcion()
        {
            return "figura geometrica Circulo";
        }
        //Override es el que ralaciona con la clase abstracta(Principal) 
        public override double Area()
        {
            return (radio * radio) * Math.PI;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Selecciona una figura Geometrica");
            Console.WriteLine("1. Cuadrilatero");
            Console.WriteLine("2. Triangulo");
            Console.WriteLine("3. Circulo");
            Console.WriteLine("ingresar un numero entero del 1 al 3");
            string input = Console.ReadLine();
            int opcion;
            if (!int.TryParse(input, out opcion))
            {
                Console.WriteLine("Error: debes ingresar un numero entero");
                return;
            }
            else
            {
                Figurageometrica figura = null;
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese la base del Cuadrilatero");
                        if (!double.TryParse(Console.ReadLine(), out double baseCuadrilatero))
                        {
                            Console.WriteLine("Error: debes ingresar un numero para el Cuadrilatero");
                            return;
                        }
                        if (!double.TryParse(Console.ReadLine(), out double alturaCuadrilatero))
                        {
                            Console.WriteLine("ingresa la altura de un numero para el Cuadrilatero");
                            return;
                        }
                        figura = new Cuadrilatero(baseCuadrilatero, alturaCuadrilatero);
                        break;

                    case 2:
                        Console.WriteLine("Ingresa la base del Triangulo:");
                        if (!double.TryParse(Console.ReadLine(), out double basetri))
                        {
                            Console.WriteLine("Error: Entrada invalida para la base. ");
                            return;
                        }
                        Console.WriteLine("Ingresa la altura de Triangulo:");
                        if ((!double.TryParse(Console.ReadLine(), out double alturatri)))
                        {
                            Console.WriteLine("Error: Entrada invalida para el Triangulo");
                            return;
                        }
                        figura = new Triangulo(basetri, alturatri);
                        break;
                    case 3:
                        Console.WriteLine("Ingresa el radio del Circulo: ");
                        if (!double.TryParse(Console.ReadLine(), out double radio))
                        {
                            Console.WriteLine("Error: Entrada invalida para el radio:");
                            return;
                        }
                        figura = new Circulo(radio);
                        break;
                    default:
                        Console.WriteLine("Opcion no valida");
                        return;
                }
                Console.WriteLine(figura.Descripcion());
                Console.WriteLine($"El Area es: {figura.Area():F2}");
                Console.ReadKey();
            }

        }
    }
}