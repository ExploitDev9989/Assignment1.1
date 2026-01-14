using System.Data.Common;

namespace Assignment1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            // start of getting the users input data

            Console.WriteLine("Assignment 1.1 test application");

            string name;
            double age;
            Console.WriteLine("Please enter your name below:");
            name = Console.ReadLine();

            Console.WriteLine("Please enter your age below:");
            age = double.Parse(Console.ReadLine());

            Console.WriteLine("Where are you located?");
            string location=Console.ReadLine();
            Console.WriteLine("Whats your favorate color?");
            string color=Console.ReadLine();
            Console.WriteLine("Hello " + name + ", you are " + age + " years young, live in " + location + " and your favorite color is " + color + "!");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Lets do some math! Please enter 2 numbers you would like to divide.");



            // start of the math part
            // If you want to get a decimal, you have to use decimal and not integer. Integer is for a whole number.
            double number1, number2, sum;
            Console.WriteLine("Enter first number:");
            number1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number:");
            number2 = double.Parse(Console.ReadLine());
            Console.WriteLine();
            sum = number1 + number2;
            // double for decimal numbers
            double a = (number1 / number2);
            
           //Addition
            Console.WriteLine("The sum of " + number1 + " Plus " + number2 + " is: " + sum);
            Console.WriteLine();
            //Division
            Console.WriteLine($"The sum of " + number1 + " divided by " + number2 + " is: " + a);
            Console.WriteLine();
            //Final Mesasage to user
            Console.WriteLine("Thank you and have a great day! Press any key 2 times to exit..."); 
            Console.ReadKey();
  


        }
    }
}
