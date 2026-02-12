using System.ComponentModel.Design;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace Ball_and_cups
{
    internal class Program
    {
        static void Main(string[] args)


        {

            string kop = "";

            while (kop != "n")
            {

                Random random = new Random();
                int num1 = random.Next(1, 4);




                Console.WriteLine("Vælg , hvilken kop du tror kuglen ligger i ( 1 , 2 eller 3 ?) \n");
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine("");


                Console.SetCursorPosition(0, 2);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("#");
                Console.SetCursorPosition(0, 3);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("1");

                Console.SetCursorPosition(15, 2);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("#");
                Console.SetCursorPosition(15, 3);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("2");

                Console.SetCursorPosition(30, 2);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("#");
                Console.SetCursorPosition(30, 3);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("3");
                Console.ResetColor();




                Console.WriteLine("\n");
                Console.Write("Indtast kop nummer: ");
                string input = Console.ReadLine();
                int guss = Convert.ToInt32(input);
                Console.WriteLine("");



                if (guss == num1)
                {

                    Console.WriteLine("Du gættet rigtigt, den lå i kop : " + num1);

                }
                else
                {

                    Console.WriteLine("Du gættet forkert koppen lå i kop : " + num1);


                }







                Console.WriteLine("Enter for prøv igen (n) for at afslutte");
                kop = Console.ReadLine();



            }
        }
    }
}
