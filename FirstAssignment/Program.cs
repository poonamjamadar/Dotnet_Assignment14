using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Assignment Menu =====");
                Console.WriteLine("1. Display Hello Message");
                Console.WriteLine("2. Addition, Subtraction, Product, Quotient of two numbers");
                Console.WriteLine("3. Operations depending upon choice (if-else / switch)");
                Console.WriteLine("4. Display your name 10 times");
                Console.WriteLine("5. Display all EVEN numbers (using for, while, do-while)");
                Console.WriteLine("6. Display all ODD numbers (using for, while, do-while)");
                Console.WriteLine("7. Display table of a number (using all loops)");
                Console.WriteLine("8. Display numbers from 100 to 5 with gap of 3");
                Console.WriteLine("9. Declare integers and display in ONE line");
                Console.WriteLine("10. Declare integers and display in SEPARATE lines");
                Console.WriteLine("0. Exit");

                int choice = ReadInt("Choose option (0-10): ");

                switch (choice)
                {
                    case 1: DisplayHello(); break;
                    case 2: BasicOperations(); break;
                    case 3: OperationsWithChoice(); break;
                    case 4: DisplayName10Times(); break;
                    case 5: EvenNumbersMenu(); break;
                    case 6: OddNumbersMenu(); break;
                    case 7: TableAllLoops(); break;
                    case 8: Numbers100to5By3(); break;
                    case 9: ShowIntsOneLine(); break;
                    case 10: ShowIntsSeparateLines(); break;
                    case 0: return;
                    default: Console.WriteLine("Invalid option."); break;
                }

                Console.WriteLine("\nPress Enter to return to menu...");
                Console.ReadLine();
            }
        }

        static int ReadInt(string prompt)
        {
            int val;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out val)) return val;
                Console.WriteLine("Invalid input, enter a valid integer.");
            }
        }

        static void DisplayHello() { Console.WriteLine("\nHello! Welcome to your .NET Assignment."); }

        static void BasicOperations()
        {
            int a = ReadInt("Enter first number: ");
            int b = ReadInt("Enter second number: ");
            Console.WriteLine($"Addition: {a + b}");
            Console.WriteLine($"Subtraction: {a - b}");
            Console.WriteLine($"Product: {a * b}");
            if (b != 0) Console.WriteLine($"Quotient: {(double)a / b}");
            else Console.WriteLine("Quotient: Division by zero not allowed.");
        }

        static void OperationsWithChoice()
        {
            int a = ReadInt("Enter first number: ");
            int b = ReadInt("Enter second number: ");
            Console.WriteLine("Choose operation: 1.Add  2.Subtract  3.Multiply  4.Divide");
            int op = ReadInt("Enter choice (1-4): ");

            switch (op)
            {
                case 1: Console.WriteLine($"Result: {a + b}"); break;
                case 2: Console.WriteLine($"Result: {a - b}"); break;
                case 3: Console.WriteLine($"Result: {a * b}"); break;
                case 4: if (b != 0) Console.WriteLine($"Result: {(double)a / b}"); else Console.WriteLine("Division by zero not allowed."); break;
                default: Console.WriteLine("Invalid choice"); break;
            }
        }

        static void DisplayName10Times()
        {
            Console.Write("\nEnter your name: ");
            string name = Console.ReadLine();
            for (int i = 1; i <= 10; i++)
                Console.WriteLine($"{i}. {name}");
        }

        static void EvenNumbersMenu()
        {
            int start = ReadInt("Start number: ");
            int end = ReadInt("End number: ");
            Console.WriteLine("\nUsing FOR loop:");
            for (int i = start; i <= end; i++) if (i % 2 == 0) Console.Write(i + " ");
            Console.WriteLine("\nUsing WHILE loop:");
            int w = start; while (w <= end) { if (w % 2 == 0) Console.Write(w + " "); w++; }
            Console.WriteLine("\nUsing DO-WHILE loop:");
            int d = start; if (d <= end) { do { if (d % 2 == 0) Console.Write(d + " "); d++; } while (d <= end); }
        }

        static void OddNumbersMenu()
        {
            int start = ReadInt("Start number: ");
            int end = ReadInt("End number: ");
            Console.WriteLine("\nUsing FOR loop:");
            for (int i = start; i <= end; i++) if (i % 2 != 0) Console.Write(i + " ");
            Console.WriteLine("\nUsing WHILE loop:");
            int w = start; while (w <= end) { if (w % 2 != 0) Console.Write(w + " "); w++; }
            Console.WriteLine("\nUsing DO-WHILE loop:");
            int d = start; if (d <= end) { do { if (d % 2 != 0) Console.Write(d + " "); d++; } while (d <= end); }
        }

        static void TableAllLoops()
        {
            int n = ReadInt("\nEnter number for table: ");
            int upto = ReadInt("Enter multiplier upto: ");
            Console.WriteLine("\nUsing FOR loop:"); for (int i = 1; i <= upto; i++) Console.WriteLine($"{n} x {i} = {n * i}");
            Console.WriteLine("\nUsing WHILE loop:"); int w = 1; while (w <= upto) { Console.WriteLine($"{n} x {w} = {n * w}"); w++; }
            Console.WriteLine("\nUsing DO-WHILE loop:"); int d = 1; if (upto >= 1) { do { Console.WriteLine($"{n} x {d} = {n * d}"); d++; } while (d <= upto); }
        }

        static void Numbers100to5By3()
        {
            Console.WriteLine("\nNumbers from 100 to 5 with gap 3:");
            for (int i = 100; i >= 5; i -= 3) Console.Write(i + " ");
        }

        static void ShowIntsOneLine()
        {
            int a = 10, b = 20, c = 30;
            Console.WriteLine($"\nValues in one line: {a} {b} {c}");
        }

        static void ShowIntsSeparateLines()
        {
            int a = 10, b = 20, c = 30;
            Console.WriteLine($"\na = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"c = {c}");
        }
    }
}
