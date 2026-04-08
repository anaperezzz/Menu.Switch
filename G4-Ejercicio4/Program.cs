using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace G4_Ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = " 2 Menusss";
            Console.Clear();

            Console.Write("\t\t");
            //int menu;
            Double dolaresc, dolares, millasa, millasb, gc, gf, area, op2;
            Double num,bas,h,areat;
            Char op;

            Console.WriteLine("\n\t ********MENU 1*******");
            Console.WriteLine("\t\ta. Conversion de colones a dolares ");
            Console.WriteLine("\t\tb. Conversion de millas a kms ");
            Console.WriteLine("\t\tc. Conversion de grados Celsius a grados faren ");
            Console.WriteLine("\t\td. Segundo Menú ");
            Console.WriteLine("\t\te. Fin del Menú ");
            Console.Write("\t Ingrese su opcion a ejecutar");
            op = Char.Parse(Console.ReadLine());


            if (op == 'a' || op == 'b' || op == 'c' || op == 'e')
            {
                switch (op)
                {
                    case 'a':

                        Console.WriteLine("\n\t **Conversor de Colones a Dolares**");
                        Console.Write("\n\t Ingrese la cantidad de colones a convertir ");
                        dolaresc = Double.Parse(Console.ReadLine());
                        dolares = dolaresc* 0.11;
                        Console.WriteLine($"\n\t ${dolaresc}colones en dolares son {dolares}");

                        break;

                    case 'b':
                        Console.WriteLine("\n\t **Conversor de Millas a km**");
                        Console.Write("\n\t Ingrese la cantidad de millas ");
                        millasa = Double.Parse(Console.ReadLine());
                        millasa = millasa;
                        millasb = millasa * 1.60934;
                        Console.WriteLine($"\n\t En {millasa} millas hay {millasb}km ");
                        break;

                    case 'c':
                        Console.WriteLine("\n\t **Conversor de Grados C a F **");
                        Console.Write("\n\t Ingrese sus grados C ");
                        gc = Double.Parse(Console.ReadLine());
                        gc = gc;
                        gf = gc * 32;
                        Console.WriteLine($"\n\t En {gc}°C hay {gf}°F ");
                        break;

                    default:

                        Console.Write("\t\nFin de menu");

                        break;

                }

            }
            else if (op == 'd')
            {
                Console.Clear();
                Console.WriteLine("\n\t ********MENU 2*******");
                Console.WriteLine("\t\t1. Numero positivo o negativo ");
                Console.WriteLine("\t\t2. Area de un triangulo ");
                Console.WriteLine("\t\t3. fin del submenu ");
                Console.Write("\t Ingrese su opcion a ejecutar");
                op2 = Double.Parse(Console.ReadLine());

                switch (op2)
                {
                    case 1:
                        Console.WriteLine("\n\t **Numero Positivo o negativo**");
                        Console.Write("\n\t Ingrese su numero");
                        num = Double.Parse(Console.ReadLine());

                        if (num < 0)
                        {
                            Console.WriteLine($"\n\t El numero {num} es negativo ");
                        }
                        else
                        {
                            Console.WriteLine($"\n\t El numero {num} es positivo");
                        }

                        break;
                    case 2:
                        Console.WriteLine("\n\t ** Calcular Area de un triangulo **");
                        Console.Write("\n\t Ingrese la base de su triangulo ");
                        bas = Double.Parse(Console.ReadLine());
                        Console.Write("\n\t Ingrese la altura de su triangulo ");
                        h = Double.Parse(Console.ReadLine());

                        area = ((bas * h) / 2);

                        Console.WriteLine($"\n\t El area de su triangulo es {Math.Round(area, 2)} ");
                        break;

                    case 3:
                        Console.Write("\t\nFin de menu");

                    break;

                    default:

                        Console.Write("\t\t Ingrese un numero valido ");

                        break;

                }
            }
            else
            {
                Console.Write("\t\t Ingrese un numero valido ");
            }
            Console.ReadKey();
        }
    }
}
