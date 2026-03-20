/*using System;

class Program
{
    static void Main()
    {
        for (int i = 2; i <= 50; i += 2)
        {
            Console.Write(i + " ");
        }
    }
}
*/

/*using System;

class Program
{
    static void Main()
    {
        string password = "Hash";
        string userpass;

        do
        {
            Console.Write("Enter the password to login -->");
            userpass = Console.ReadLine();
        }

        while (userpass != password);
        Console.WriteLine("~~~~Correct Password---Access Granted!~~~~");

    }
}
*/
/*using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine());

        long factorial = 1;

        for (int i = 1; i <= number; i++)
        {
            factorial *= i;
        }

        Console.WriteLine("Factorial of " + number + " is " + factorial);
    }
}
*/


/*using System;

class Program
{
    static void Main()
    {
        int number, sum = 0;

        Console.Write("Enter numbers to add to a sum -- enter 0 to terminate: -->");

        do
        {
            number = int.Parse(Console.ReadLine());
            Console.Write("Enter a number --> ");
            sum += number;



        } while (number != 0);

        Console.WriteLine("Sum of all numbers = " + sum);
        Console.WriteLine("Program Terminated!!");
    }
}*/

using System;

class Program
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n~~~~~MENU ~~~~~");
            Console.WriteLine("1. Display numbers 1–10");
            Console.WriteLine("2. Display even numbers 1–20");
            Console.WriteLine("3. Display odd numbers 1–20");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\nNumbers from 1 to 10:");
                    for (int i = 1; i <= 10; i++)
                    {
                        Console.Write(i + " ");
                    }
                    Console.WriteLine();
                    break;

                case 2:
                    Console.WriteLine("\nEven numbers from 1 to 20:");
                    for (int i = 2; i <= 20; i += 2)
                    {
                        Console.Write(i + " ");
                    }
                    Console.WriteLine();
                    break;

                case 3:
                    Console.WriteLine("\nOdd numbers from 1 to 20:");
                    for (int i = 1; i <= 20; i += 2)
                    {
                        Console.Write(i + " ");
                    }
                    Console.WriteLine();
                    break;

                case 4:
                    Console.WriteLine("\nExiting program...");
                    break;

                default:
                    Console.WriteLine("\nInvalid choice! Please select 1–4.");
                    break;
            }

        } while (choice != 4);

        Console.WriteLine("Program Terminated!");
    }
}
