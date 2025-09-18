using System.Runtime.InteropServices;

namespace _0916hazi
{
    internal class Program
    {
       
        static void F1(string[] args)
        {
            Console.WriteLine("1. feladat:");
            Console.WriteLine("Név:");
            string name = Console.ReadLine()!;
            Console.WriteLine($"Üdv, {name}!");
        }
        static void F3(string[] args)
        {
            Console.WriteLine("3.feladat: ");

            
            Console.WriteLine("Add meg azt a számot, amelynek a kétszeresét szeretnéd: ");
            int number = int.Parse(Console.ReadLine()!);

            Console.WriteLine($"Eredmény: {number * 2} a számod kétszer!");
        }
        static void F4(string[] args)
        {
            Console.WriteLine("4.feladat: ");

            Console.WriteLine("Adj meg két számot!: ");

            int number = int.Parse(Console.ReadLine()!);
            int number1 = int.Parse(Console.ReadLine()!);

            Console.WriteLine($"A számok összege: {number + number1}");
            Console.WriteLine($"A számok különbsége: {number - number1}");
            Console.WriteLine($"A számok szorzatuk: {number * number1}");
            Console.WriteLine($"A számok hányadosuk: {number / number1}");
        }

        static void F5(string[] args)
        {
            Console.WriteLine("5.feladat: ");

            Console.WriteLine("Adj meg két számot!: ");
            int number = int.Parse(Console.ReadLine()!);
            int number1 = int.Parse(Console.ReadLine()!);

            if (number1 > number)
            {
                Console.WriteLine(number1);
            }
            else if (number1 < number)
            {
                Console.WriteLine(number);
            }
            else
            {
                Console.WriteLine("Épp akkora az első, mint a második!");
            }
        }
        static void F6(string[] args)
        {
           
        }
        static void F7(string[] args)
        {
            Console.WriteLine("7.feladat!: ");
            
            Console.WriteLine("Írd be a háromszög oldalait!");
            int number1 = int.Parse(Console.ReadLine()!);
            int number2 = int.Parse(Console.ReadLine()!);
            int number3 = int.Parse(Console.ReadLine()!);

            if (number1 + number2 > number3 || number2 + number3 > number1|| number3 + number2 > number1)
            {
                Console.WriteLine("A háromszög lehetséges!");
            }
            else
            {
                Console.WriteLine("Ilyen adatokkal nem létezik háromszög, próbéld újra!");
            }
        }
        static void F8(string[] args)
        {
            Console.WriteLine("8.feladat!: ");
            Console.WriteLine("Két számot kérek!: ");
            int number = int.Parse(Console.ReadLine()!);
            int number1 = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Ezek mértani közepe: {(number + number1) % 2} !");
        }
        static void F9(string[] args)
        {
            
        }
        static void F10(string[] args)
        {

        }
        static void F11(string[] args)
        {
            
        }
        static void F12(string[] args)
        {
            Console.WriteLine("Egy téglatest adatait kérem!: ");

            Console.Write("Első él hossza!: ");
            double A = Convert.ToDouble(Console.ReadLine());

            Console.Write("Második él hossza!:  ");
            double B = Convert.ToDouble(Console.ReadLine());

            Console.Write("Harmadik él hossza!: ");
            double C = Convert.ToDouble(Console.ReadLine());

            double tegla_terfogat = A * B * C;

            double tegla_felszin = 2 * (A * B + A * C + B * C);
            
            Console.WriteLine("$A felszíne {tegla_felszin} ");
            Console.WriteLine("$A térfogata {tegla_terfogat} ");
        }
        static void F13(string[] args)
        {
            Console.WriteLine("Egy kör adatait kérem!: ");

            double d = Convert.ToDouble(Console.ReadLine());

            double r = d / 2;

            double kor_kerulet = 2 * Math.PI * r;
            double kor_terulet = Math.PI * r * r;

            Console.WriteLine($"Kerület: { kor_terulet} !");
            Console.WriteLine($"Terület: {kor_terulet}");
        }
        static void F14(string[] args) { }

        static void F15(string[] args)
        {
            string separator = " ";   
            Console.WriteLine("Kérek egy számot!: ");
            int separated_num = int.Parse(Console.ReadLine()!);

            for (int i = 1; i < separated_num; i++)
            {
                Console.Write(i + separator);
            }
        }

        static void F16(string[] args)
        {
            
            int num = int.Parse(Console.ReadLine()!);

            for (int i = 1; i < num; i++)
            {
                Console.WriteLine(i);
            }
        }

        static void F17(string[] args)
        {

        }

        static void F18(string[] args)
        {

        }

        static void F19(string[] args)
        {

        }

        static void F20(string[] args)
        {


            Console.WriteLine("Hatványalap: ");
            int num_base = int.Parse(Console.ReadLine()!);

            Console.Write("Hatványitevő: ");
            int pow = int.Parse(Console.ReadLine()!);

            Console.WriteLine("A szám eredménye: " + Math.Pow(num_base, pow));

        }

        static void F21(string[] args)
        {
            Console.WriteLine("Kérek egy pozitív számot!");

            int evennum = int.Parse(Console.ReadLine()!);
            
        }


    }   
}
